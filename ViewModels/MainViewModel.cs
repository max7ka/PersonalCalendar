using PersonalCalendar.Models;
using PersonalCalendar.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace PersonalCalendar.ViewModels;

public class RelayCommand : ICommand
{
    private readonly Action<object?> _exec;
    public RelayCommand(Action<object?> exec) => _exec = exec;
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? p) => true;
    public void Execute(object? p) => _exec(p);
}

public class MainViewModel : INotifyPropertyChanged
{
    private readonly AppData _data;

    public ObservableCollection<Habit> Habits { get; } = new();
    public ObservableCollection<NewsItem> News { get; } = new();

    public MainViewModel()
    {
        _data = StorageService.Load();
        foreach (var h in _data.Habits) Habits.Add(h);

        SaveCommand = new RelayCommand(_ => SaveAll());
        AddHabitCommand = new RelayCommand(_ => AddHabit());
        MarkHabitCommand = new RelayCommand(p => MarkHabit(p as Habit));
        DrawTarotCommand = new RelayCommand(_ => DrawTarot());
        //RollDiceCommand = new RelayCommand(_ => RollDice());
        LoadNewsCommand = new RelayCommand(async _ => await LoadNewsAsync());
        LikeNewsCommand = new RelayCommand(p => Feedback(p as NewsItem, +2));
        DislikeNewsCommand = new RelayCommand(p => Feedback(p as NewsItem, -1));
        RefreshProfileCommand = new RelayCommand(_ => RefreshProfile());
    }

    // ---- Profile ----
    public string Name
    {
        get => _data.Profile.Name;
        set { _data.Profile.Name = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProfileInfo)); }
    }
    public DateTime BirthDate
    {
        get => _data.Profile.BirthDate;
        set { _data.Profile.BirthDate = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProfileInfo)); }
    }
    public string NewInterest { get; set; } = "";
    public string ProfileInfo
    {
        get
        {
            var age = ProfileService.CalculateAge(_data.Profile.BirthDate);
            var zodiac = ProfileService.GetZodiac(_data.Profile.BirthDate);
            var interests = string.Join(", ", _data.Profile.Interests);
            return $"Возраст: {age} • Знак зодиака: {zodiac}\nИнтересы: {interests}";
        }
    }

    public ICommand RefreshProfileCommand { get; }
    private void RefreshProfile()
    {
        if (!string.IsNullOrWhiteSpace(NewInterest) && !_data.Profile.Interests.Contains(NewInterest))
        {
            _data.Profile.Interests.Add(NewInterest.Trim());
            NewInterest = "";
        }
        OnPropertyChanged(nameof(ProfileInfo));
        SaveAll();
    }

    // ---- Horoscope ----
    public DateTime SelectedDay { get; set; } = DateTime.Today;
    public string HoroscopeText { get; private set; } = "";
    public void UpdateHoroscope()
    {
        var zodiac = ProfileService.GetZodiac(_data.Profile.BirthDate);
        HoroscopeText = HoroscopeService.GetDaily(zodiac, SelectedDay);
        OnPropertyChanged(nameof(HoroscopeText));
    }

    // ---- Habits ----
    public string NewHabitName { get; set; } = "";
    public ICommand AddHabitCommand { get; }
    public ICommand MarkHabitCommand { get; }

    private void AddHabit()
    {
        if (string.IsNullOrWhiteSpace(NewHabitName)) return;
        var h = new Habit { Name = NewHabitName.Trim() };
        Habits.Add(h);
        _data.Habits.Add(h);
        NewHabitName = "";
        SaveAll();
    }

    private void MarkHabit(Habit? h)
    {
        if (h == null) return;
        h.MarkToday(true);
        SaveAll();
        //OnPropertyChanged(nameof(Habits));
    }

    // ---- Tarot / Dice ----
    public string TarotText { get; private set; } = "";
    public string DiceText { get; private set; } = "";
    public ICommand DrawTarotCommand { get; }
    //public ICommand RollDiceCommand { get; }

    private TarotCard? _currentTarot;
    public TarotCard? CurrentTarot
    {
        get => _currentTarot;
        private set { _currentTarot = value; OnPropertyChanged(); }
    }

    private void DrawTarot()
    {
        CurrentTarot = TarotService.Draw();
        TarotText = $"{CurrentTarot.Name}\n{CurrentTarot.Meaning}";
        OnPropertyChanged(nameof(TarotText));
    }

    private void RollDice()
    {
        RollDiceValue();
    }

    public int RollDiceValue()
    {
        var value = Random.Shared.Next(1, 7);
        DiceText = $"🎲 {value}";
        OnPropertyChanged(nameof(DiceText));
        return value;
    }

    // ---- News ----
    public ICommand LoadNewsCommand { get; }
    public ICommand LikeNewsCommand { get; }
    public ICommand DislikeNewsCommand { get; }

    private async System.Threading.Tasks.Task LoadNewsAsync()
    {
        var raw = await NewsService.FetchAsync();

        // Персонализация
        foreach (var n in raw)
        {
            // причина: совпадение с интересами
            var matched = _data.Profile.Interests
                .FirstOrDefault(i => !string.IsNullOrWhiteSpace(i) &&
                                     n.Title.Contains(i, StringComparison.OrdinalIgnoreCase));
            if (matched != null) n.Reason = $"Соответствует интересу: {matched}";

            // вес темы
            if (_data.TopicScores.TryGetValue(n.Topic, out var score))
                n.Reason = string.IsNullOrEmpty(n.Reason)
                    ? $"Тема «{n.Topic}»: вес {score}"
                    : n.Reason + $" • Тема «{n.Topic}»: вес {score}";
        }

        // Сортировка: интересы/вес выше, негативные веса — вниз
        var sorted = raw
            .OrderByDescending(n => _data.TopicScores.TryGetValue(n.Topic, out var s) ? s : 0)
            .ThenByDescending(n => !string.IsNullOrEmpty(n.Reason) ? 1 : 0)
            .ToList();

        News.Clear();
        foreach (var n in sorted) News.Add(n);
    }

    private void Feedback(NewsItem? n, int delta)
    {
        if (n == null) return;
        if (!_data.TopicScores.ContainsKey(n.Topic)) _data.TopicScores[n.Topic] = 0;
        _data.TopicScores[n.Topic] += delta;
        SaveAll();
        MessageBox.Show($"Тема «{n.Topic}»: вес теперь {_data.TopicScores[n.Topic]}");
    }

    // ---- Save ----
    public ICommand SaveCommand { get; }
    private void SaveAll()
    {
        _data.Habits = Habits.ToList();
        StorageService.Save(_data);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? p = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
}
