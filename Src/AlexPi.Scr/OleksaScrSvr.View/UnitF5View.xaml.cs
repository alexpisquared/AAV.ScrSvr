using System.Windows.Threading;

namespace OleksaScrSvr.View;

public partial class UnitF5View
{
  readonly DispatcherTimer _playbackTimer = new()
  {
    Interval = TimeSpan.FromSeconds(15)
  };

  public UnitF5View()
  {
    InitializeComponent();

    _playbackTimer.Tick += OnPlaybackTimerTick;
  }

  void OnMediaOpened(object sender, System.Windows.RoutedEventArgs e) => SchedulePlayback();

  void OnMediaEnded(object sender, System.Windows.RoutedEventArgs e)
  {
    mediaElement.Position = TimeSpan.Zero;
    SchedulePlayback();
  }

  void SchedulePlayback()
  {
    //Console.Beep(100, 500);
    _playbackTimer.Stop();
    _playbackTimer.Start();
  }

  void OnPlaybackTimerTick(object? sender, EventArgs e)
  {
    //Console.Beep(2500, 500);
    _playbackTimer.Stop();
    mediaElement.Play();
  }
}