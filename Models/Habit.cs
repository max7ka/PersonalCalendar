using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PersonalCalendar.Models;

public class Habit : INotifyPropertyChanged
{
    private string _name = "";
    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public Dictionary<string, bool> CheckIns { get; set; } = new();

    public int CheckInsCount => CheckIns.Count;

    public bool IsDoneToday =>
        CheckIns.TryGetValue(DateTime.Today.ToString("yyyy-MM-dd"), out var v) && v;

    public void MarkToday(bool done)
    {
        CheckIns[DateTime.Today.ToString("yyyy-MM-dd")] = done;
        OnPropertyChanged(nameof(CheckInsCount));
        OnPropertyChanged(nameof(IsDoneToday));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? p = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
}