using Day03ListGridViewPeople;
using Microsoft.Win32; 
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq; 
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace Day03PeopleList
{
    public partial class MainWindow : Window
    {
        List<Person> people = new List<Person>();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
            RefreshList();
        }

        // 1. ADD PERSON
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TbxName.Text)) throw new Exception("Name required");

                Person p = new Person
                {
                    Name = TbxName.Text,
                    Age = int.Parse(TbxAge.Text),
                    Email = TbxEmail.Text
                };

                people.Add(p);
                RefreshList();
                ResetInputs(); // 
                LblStatus.Text = "Person added successfully.";  
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 2. SELECTION CHANGED (Populate Inputs for Edit)
        private void LsvPeople_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // If an item is selected, fill boxes
            if (LsvPeople.SelectedItem is Person selectedPerson)
            {
                TbxName.Text = selectedPerson.Name;
                TbxAge.Text = selectedPerson.Age.ToString();
                TbxEmail.Text = selectedPerson.Email;
            }
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (LsvPeople.SelectedItem is Person selectedPerson)
            {
                // Update object directly
                selectedPerson.Name = TbxName.Text;
                selectedPerson.Age = int.Parse(TbxAge.Text);
                selectedPerson.Email = TbxEmail.Text;

                RefreshList();
                ResetInputs();
                LblStatus.Text = "Person updated.";
            }
        }

        
        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            // Use LINQ OrderBy
            people = people.OrderBy(p => p.Name).ToList();
            RefreshList();
            LblStatus.Text = "List sorted by Name.";
        }

        
        private void MiExport_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files|*.txt|Data Files|*.data|All Files|*.*"; // Add filters 

            if (sfd.ShowDialog() == true)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    [cite_start]// Loop through ONLY selected items 
                    foreach (Person p in LsvPeople.SelectedItems)
                    {
                        sw.WriteLine($"{p.Name};{p.Age};{p.Email}");
                    }
                }
                LblStatus.Text = "Selected items exported.";
            }
        }

        // HELPER: Refresh UI
        private void RefreshList()
        {
            LsvPeople.ItemsSource = null; // Reset binding
            LsvPeople.ItemsSource = people; // Re-bind
        }

        [cite_start]// HELPER: Reset Inputs 
        private void ResetInputs()
        {
            TbxName.Clear();
            TbxAge.Clear();
            TbxEmail.Clear();
            LsvPeople.SelectedItem = null; // Deselect list
        }

        // HELPER: Load Data (Stub)
        private void LoadData() { /* Add file reading logic here */ }

        private void MiExit_Click(object sender, RoutedEventArgs e) => Close();
    }
}