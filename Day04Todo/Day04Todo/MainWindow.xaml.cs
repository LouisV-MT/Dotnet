using System;
using System.Linq; 
using System.Windows;
using System.Windows.Controls;
using System.IO;
using Microsoft.Win32;
using System.Data.Entity;

namespace Day04Todo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TodoContext _context = new TodoContext();
        public MainWindow()
        {
            InitializeComponent();
            ComboStatus.ItemsSource = Enum.GetValues(typeof(TodoStatus));
            ComboStatus.SelectedIndex = 0;
            DpDueDate.SelectedDate = DateTime.Today;
            RefreshList();
        }

        private void RefreshList()
        {
            LstTodos.ItemsSource = null;
            LstTodos.ItemsSource = _context.Todos.ToList();
        }

        private void ResetInputs()
        {
            TbxTask.Clear();
            SldrDiff.Value = 1;
            DpDueDate.SelectedDate= DateTime.Today;
            ComboStatus.SelectedIndex = 0;
            LstTodos.SelectedItem= null;
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.txt)|*.txt";
            sfd.DefaultExt= ".txt";
            if(sfd.ShowDialog() == true)
            {
                using(StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    foreach(var item in _context.Todos)
                    {
                        sw.WriteLine(item.ToString());
                    }
                }
                MessageBox.Show("Export completed successfully.", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void LstTodos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LstTodos.SelectedItem is TodoItem item)
            {
                TbxTask.Text= item.Task;
                SldrDiff.Value= item.Difficulty;
                DpDueDate.SelectedDate= item.DueDate;
                ComboStatus.SelectedItem= item.Status;

                BtnDelete.IsEnabled= true;
                BtnUpdate.IsEnabled= true;
                BtnAdd.IsEnabled = true;
            }
            else
            {
                BtnDelete.IsEnabled= false;
                BtnUpdate.IsEnabled= false;
                BtnAdd.IsEnabled = true;
            }
        }

        private void SldrDiff_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (LblDiffValue != null) LblDiffValue.Text = SldrDiff.Value.ToString();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(TbxTask.Text) || TbxTask.Text.Length >100)
            {
                MessageBox.Show("Task must be non-empty and at most 100 characters long.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if(DpDueDate.SelectedDate == null)
            {
                MessageBox.Show("Please select a valid due date.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            TodoItem newItem = new TodoItem
            {
                Task = TbxTask.Text.Trim(),
                Difficulty = (int)SldrDiff.Value,
                DueDate = DpDueDate.SelectedDate.Value,
                Status = (TodoStatus)ComboStatus.SelectedItem
            };
            _context.Todos.Add(newItem);
            _context.SaveChanges();
            RefreshList();
            ResetInputs();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (LstTodos.SelectedItem is TodoItem selected)
            {
                _context.Todos.Remove(selected);
                _context.SaveChanges();
                RefreshList();
                ResetInputs();

            }
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (LstTodos.SelectedItem is TodoItem selected)
            {
                selected.Task = TbxTask.Text;
                selected.Difficulty = (int)SldrDiff.Value;
                selected.DueDate = DpDueDate.SelectedDate.Value;
                selected.Status = (TodoStatus)ComboStatus.SelectedItem;

                _context.SaveChanges();
                RefreshList();
                ResetInputs();
            }
        }
    }
}