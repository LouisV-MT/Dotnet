using System;
using System.Collections.Generic; 
using System.IO;                  
using System.Windows;             

namespace Day02AllInputs
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                
                string name = TbxName.Text;
                
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Please enter a name.");
                    return;
                }

                // 2. GET AGE GROUP (Radio Buttons)
                string ageGroup = "Unknown";
                if (RbnYoung.IsChecked == true) ageGroup = "18-35";
                else if (RbnOld.IsChecked == true) ageGroup = "36+";

                // 3. GET PETS (The Tricky Part)
                
                List<string> selectedPets = new List<string>();

                if (CbxCat.IsChecked == true) selectedPets.Add("cat");
                if (CbxDog.IsChecked == true) selectedPets.Add("dog");
                if (CbxOther.IsChecked == true) selectedPets.Add("other");

                
                string petsString = string.Join(",", selectedPets);

                
                if (string.IsNullOrEmpty(petsString)) petsString = "none";

                // 4. GET COUNTRY
                string country = ComboCountry.Text;

                // 5. GET SLIDER VALUE
                int age = (int)SldrAge.Value;

                // 6. FORMAT THE LINE
                
                string line = $"{name};{ageGroup};{petsString};{country};{age}";

                // 7. APPEND TO FILE
               
                File.AppendAllText("data.txt", line + Environment.NewLine);

                MessageBox.Show("Data saved successfully!");
            }
            catch (IOException ex)
            {
                
                MessageBox.Show($"Error saving to file: {ex.Message}");
            }
            catch (Exception ex)
            {
                
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }
    }
}