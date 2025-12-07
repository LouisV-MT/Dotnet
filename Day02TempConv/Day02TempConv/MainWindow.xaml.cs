using System;
using System.Windows;

namespace Day02MultiTempConv
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            UpdateTemperatures(SldrCelsius.Value);
        }

        private void SldrCelsius_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // CRITICAL REQUIREMENT FROM NOTES:
            
            if (!this.IsLoaded)
            {
                return;
            }

            // Get value from slider
            double c = SldrCelsius.Value;

            UpdateTemperatures(c);
        }

        private void UpdateTemperatures(double c)
        {
            // Calculate Fahrenheit: (C * 9/5) + 32
            double f = (c * 9.0 / 5.0) + 32;

            
            TbxCelsius.Text = c.ToString("F1");
            TbxFahrenheit.Text = f.ToString("F1");
        }
    }
}