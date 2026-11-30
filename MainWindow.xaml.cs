using System.Windows; using System.Windows.Controls; using System.Windows.Media; using System.Windows.Threading; using Microsoft.Win32; using System.IO; using System.Collections.ObjectModel;
namespace KaiAutoFadePc;
public partial class MainWindow:Window {
 record Track(string Path){public string Name=>System.IO.Path.GetFileName(Path);}
 readonly ObservableCollection<Track> tracks=new(); readonly MediaPlayer player=new(); int index=-1; bool fading; readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromSeconds(1)};
 public MainWindow(){InitializeComponent();Queue.ItemsSource=tracks;player.Volume=Volume.Value;player.MediaEnded+=(_,_)=>{if(!fading)Next();};player.MediaFailed+=(_,e)=>Status.Text=e.ErrorException.Message;timer.Tick+=(_,_)=>UpdateClock();timer.Start();UpdateClock();Closed+=(_,_)=>{timer.Stop();player.Close();};}
 void UpdateClock(){Clock.Text=DateTime.Now.ToString("HH:mm:ss");DateLabel.Text=DateTime.Now.ToString("dddd dd MMMM yyyy",new System.Globalization.CultureInfo("th-TH"));}
 void AddFiles(object sender,RoutedEventArgs e){var d=new OpenFileDialog{Multiselect=true,Filter="Music|*.mp3;*.wav;*.wma;*.m4a;*.mp4"};if(d.ShowDialog()==true)foreach(var p in d.FileNames)if(!tracks.Any(t=>t.Path==p))tracks.Add(new(p));}
 void Start(int i){if(fading||i<0||i>=tracks.Count)return;index=i;Queue.SelectedIndex=i;player.Open(new Uri(tracks[i].Path));player.Play();NowPlaying.Text=tracks[i].Name;Status.Text="PLAYING";}
 void PlayClick(object s,RoutedEventArgs e){if(fading)return;if(Queue.SelectedIndex>=0&&Queue.SelectedIndex!=index)Start(Queue.SelectedIndex);else if(index<0)Start(0);else{player.Play();Status.Text="PLAYING";}}
 void PauseClick(object s,RoutedEventArgs e){player.Pause();Status.Text="PAUSED";}
 void Next(){if(index+1<tracks.Count)Start(index+1);else if(Loop.IsChecked==true)Start(0);else{player.Stop();index=-1;Status.Text="ENDED";}}
 void NextClick(object s,RoutedEventArgs e)=>Next();
 void VolumeChanged(object s,RoutedPropertyChangedEventArgs<double> e){if(!fading)player.Volume=e.NewValue;}
 async void FadeClick(object s,RoutedEventArgs e){if(fading)return;fading=true;double start=player.Volume;try{for(int i=0;i<=60;i++){player.Volume=start*(1-i/60.0);Status.Text=$"FADE OUT {i*100/60}%";await Task.Delay(100);}player.Pause();Status.Text="FADE COMPLETE";}finally{fading=false;Volume.Value=0;}}
}