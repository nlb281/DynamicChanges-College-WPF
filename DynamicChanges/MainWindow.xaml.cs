using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace DynamicChanges
{
    public partial class MainWindow : Window
    {
        DispatcherTimer timer;
        Random random = new Random();
        int seconds = 0;
        int elapsed = 0;

        public MainWindow()
        {
            InitializeComponent();
        }
        
        private void WidthSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            MainWin.Width = WidthSlider.Value;
        }
        
        private void HeightSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            MainWin.Height = HeightSlider.Value;
        }
        
        private void TimeTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (int.TryParse(TimeTextBox.Text, out seconds))
                {
                    elapsed = 0;

                    timer = new DispatcherTimer();
                    timer.Interval = TimeSpan.FromMilliseconds(200);
                    timer.Tick += Timer_Tick;
                    timer.Start();
                }
            }
        }
        
        private void Timer_Tick(object sender, EventArgs e)
        {
            byte r = (byte)random.Next(256);
            byte g = (byte)random.Next(256);
            byte b = (byte)random.Next(256);

            this.Background = new SolidColorBrush(Color.FromRgb(r, g, b));

            elapsed++;

            if (elapsed >= seconds * 5)
            {
                timer.Stop();
            }
        }
        
        private void CreateButtons_Click(object sender, RoutedEventArgs e)
        {
            ButtonsPanel.Children.Clear();

            if (int.TryParse(ButtonsCountTextBox.Text, out int count))
            {
                for (int i = 0; i < count; i++)
                {
                    Button btn = new Button()
                    {
                        Content = "Button " + random.Next(1000),
                        Margin = new Thickness(5),
                        Height = 30
                    };

                    ButtonsPanel.Children.Add(btn);
                }
            }
        }
    }
}