using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using System.Globalization;
using CsvHelper;
using Microsoft.Win32;

namespace MidtermTravel
{
    public partial class MainWindow : Window
    {
        TravelDbContext _context = new TravelDbContext();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshList();
        }

        private void RefreshList()
        {
            ListViewTrips.ItemsSource = _context.Trips.ToList();
        }

        private void ClearInputs()
        {
            txtDest.Clear();
            txtName.Clear();
            txtPassport.Clear();
            txtDeparture.Clear();
            txtReturn.Clear();

            ListViewTrips.SelectedItem = null;

            txtStatus.Text = "Select a trip or add a new trip";
            txtStatus.Foreground = System.Windows.Media.Brushes.Gray;
            EnableInputs(true); 

            BtnUpdate.IsEnabled = false;
            BtnDelete.IsEnabled = false;
        }

        private void EnableInputs(bool enable)
        {
            txtDest.IsEnabled = enable;
            txtName.IsEnabled = enable;
            txtPassport.IsEnabled = enable;
            txtDeparture.IsEnabled = enable;
            txtReturn.IsEnabled = enable;
        }

        private DateTime? ParseDate(string input)
        {
            if (DateTime.TryParse(input, out DateTime result))
            {
                return result;
            }
            return null;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DateTime? dep = ParseDate(txtDeparture.Text);
                DateTime? ret = ParseDate(txtReturn.Text);

                if (dep == null || ret == null)
                {
                    MessageBox.Show("Invalid date format.");
                    return;
                }

                Trip newTrip = new Trip
                {
                    Destination = txtDest.Text,
                    TravellerName = txtName.Text,
                    TravellerPassport = txtPassport.Text
                };

                newTrip.SetDepartureReturnDates(dep.Value, ret.Value);
                newTrip.Validate();

                _context.Trips.Add(newTrip);
                _context.SaveChanges();

                RefreshList();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var selected = ListViewTrips.SelectedItem as Trip;
            if (selected == null) return;

            try
            {
                var tripToUpdate = _context.Trips.Find(selected.Id);

                if (tripToUpdate != null)
                {
                    tripToUpdate.Destination = txtDest.Text;
                    tripToUpdate.TravellerName = txtName.Text;
                    tripToUpdate.TravellerPassport = txtPassport.Text;

                    DateTime? dep = ParseDate(txtDeparture.Text);
                    DateTime? ret = ParseDate(txtReturn.Text);

                    if (dep != null && ret != null)
                    {
                        tripToUpdate.SetDepartureReturnDates(dep.Value, ret.Value);
                    }
                    else
                    {
                        MessageBox.Show("Invalid date format.");
                        return;
                    }
                    tripToUpdate.Validate();
                    _context.SaveChanges();
                    RefreshList();
                    ClearInputs();
                    MessageBox.Show("Trip updated.");
                }
            }
            catch (Exception ex)
            {
                RefreshList();
                MessageBox.Show("Error updating: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (ListViewTrips.SelectedItems.Count != 1)
            {
                MessageBox.Show("Please select exactly one trip to delete.");
                return;
            }

            var selected = ListViewTrips.SelectedItem as Trip;
            if (selected != null)
            {
                var tripToDelete = _context.Trips.Find(selected.Id);
                _context.Trips.Remove(tripToDelete);
                _context.SaveChanges();
                RefreshList();
                ClearInputs();
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var selectedTrips = ListViewTrips.SelectedItems.Cast<Trip>().ToList();

            if (selectedTrips.Count == 0)
            {
                MessageBox.Show("Please select trips to export.");
                return;
            }

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "CSV Files (*.csv)|*.csv";
            dlg.FileName = "SelectedTrips.csv";

            if (dlg.ShowDialog() == true)
            {
                using (var writer = new StreamWriter(dlg.FileName))
                using (var csv = new CsvWriter(writer, CultureInfo.CurrentCulture))
                {
                    csv.Context.RegisterClassMap<TripMap>();
                    csv.WriteRecords(selectedTrips);
                }
                MessageBox.Show("Export Successful!");
            }
        }

        private void ListViewTrips_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int count = ListViewTrips.SelectedItems.Count;
            var trip = ListViewTrips.SelectedItem as Trip;

            if (count == 0)
            {
                txtStatus.Text = "Select a trip or create a new trip";
                txtStatus.Foreground = System.Windows.Media.Brushes.Gray;
                ClearInputs();
                EnableInputs(true);
                BtnUpdate.IsEnabled = false;
                BtnDelete.IsEnabled = false;
            }
            else if (count == 1 && trip != null)
            {
                txtStatus.Text = "Editing Trip " + trip.Id;
                txtStatus.Foreground = System.Windows.Media.Brushes.Black;
                EnableInputs(true);

                txtDest.Text = trip.Destination;
                txtName.Text = trip.TravellerName;
                txtPassport.Text = trip.TravellerPassport;
                txtDeparture.Text = trip.DepartureDate.ToString("d");
                txtReturn.Text = trip.ReturnDate.ToString("d");

                BtnUpdate.IsEnabled = true;
                BtnDelete.IsEnabled = true;
            }
            else
            {
                txtStatus.Text = $"{count} Trips Selected";
                txtStatus.Foreground = System.Windows.Media.Brushes.Blue;
                txtStatus.FontWeight = FontWeights.Bold;

                txtDest.Clear();
                txtName.Clear();
                txtPassport.Clear();
                txtDeparture.Clear();
                txtReturn.Clear();
                EnableInputs(false);

                BtnUpdate.IsEnabled = false;
                BtnDelete.IsEnabled = false; 
            }
        }
    }
}