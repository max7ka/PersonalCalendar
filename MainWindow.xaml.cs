using PersonalCalendar.ViewModels;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace PersonalCalendar;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainViewModel();
        DataContext = _vm;
        Loaded += (_, _) => _vm.UpdateHoroscope();
    }

    private void OnHoroscopeClick(object sender, RoutedEventArgs e)
    {
        _vm.UpdateHoroscope();
    }

    private void OnHyperlink(object sender, RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }
    private void OnTarotImageFailed(object sender, ExceptionRoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Image img)
        {
            img.Source = new BitmapImage(
                new Uri("pack://application:,,,/Images/placeholder.png"));
        }
    }

    private async void OnRollDiceClick(object sender, RoutedEventArgs e)
    {
        // 1. Блокируем повторные клики на время броска
        RollDiceButton.IsEnabled = false;

        // 2. Сбрасываем трансформации
        DiceRotate.Angle = 0;
        DiceTranslate.Y = 0;
        DiceScale.ScaleX = 1;
        DiceScale.ScaleY = 1;

        // 3. Вращение + подпрыгивание + пульсация
        var duration = TimeSpan.FromMilliseconds(900);

        var rotateAnim = new DoubleAnimation
        {
            From = 0,
            To = 720,                     // два полных оборота
            Duration = duration,
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        DiceRotate.BeginAnimation(RotateTransform.AngleProperty, rotateAnim);

        var jumpAnim = new DoubleAnimationUsingKeyFrames
        {
            Duration = duration
        };
        jumpAnim.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromPercent(0.0)));
        jumpAnim.KeyFrames.Add(new EasingDoubleKeyFrame(-25, KeyTime.FromPercent(0.25),
            new QuadraticEase { EasingMode = EasingMode.EaseOut }));
        jumpAnim.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromPercent(0.5),
            new QuadraticEase { EasingMode = EasingMode.EaseIn }));
        jumpAnim.KeyFrames.Add(new EasingDoubleKeyFrame(-12, KeyTime.FromPercent(0.7),
            new QuadraticEase { EasingMode = EasingMode.EaseOut }));
        jumpAnim.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromPercent(1.0),
            new QuadraticEase { EasingMode = EasingMode.EaseIn }));
        DiceTranslate.BeginAnimation(TranslateTransform.YProperty, jumpAnim);

        var scaleAnim = new DoubleAnimationUsingKeyFrames
        {
            Duration = duration
        };
        scaleAnim.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, KeyTime.FromPercent(0.0)));
        scaleAnim.KeyFrames.Add(new EasingDoubleKeyFrame(1.15, KeyTime.FromPercent(0.3)));
        scaleAnim.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, KeyTime.FromPercent(1.0)));
        DiceScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
        DiceScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);

        // 4. Быстрая смена "граней" во время вращения
        var rnd = new Random();
        for (int i = 0; i < 14; i++)
        {
            DiceFace.Text = $"🎲 {rnd.Next(1, 7)}";
            await Task.Delay(60);
        }

        // 5. Финальное значение из ViewModel
        var final = _vm.RollDiceValue();
        DiceFace.Text = $"🎲 {final}";

        // 6. Разблокируем кнопку
        RollDiceButton.IsEnabled = true;
    }
}