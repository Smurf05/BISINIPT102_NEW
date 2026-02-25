using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using IPT102BisInDomain.Commands;
using IPT102BisInDomain.Models;
using IPT102BisInDomain.Queries;

namespace IPT102BisInWpfApp
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private readonly IGetResident _getResident;
        private readonly ICreateResident _createResident;
        private readonly IUpdateResident _updateResident;
        private readonly IDeleteResident _deleteResident;

        private ObservableCollection<ResidentModel> _residents;
        private ObservableCollection<ResidentModel> _allResidents;
        private ResidentModel _currentResident;
        private bool _isEditMode = false;

        public MainWindow(IGetResident getResident, ICreateResident createResident,
            IUpdateResident updateResident, IDeleteResident deleteResident)
        {
            InitializeComponent();
            _getResident = getResident;
            _createResident = createResident;
            _updateResident = updateResident;
            _deleteResident = deleteResident;

            _allResidents = new ObservableCollection<ResidentModel>();
            _residents = new ObservableCollection<ResidentModel>();
            dgResidents.ItemsSource = _residents;

            _currentResident = new ResidentModel { DateOfBirth = DateTime.Now };
            DataContext = this;

            Loaded += MainWindow_Loaded;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string ModeText => _isEditMode ? "Mode: Edit" : "Mode: New";

        public Visibility SearchPlaceholderVisibility =>
            string.IsNullOrEmpty(txtSearch?.Text) ? Visibility.Visible : Visibility.Collapsed;

        public ResidentModel CurrentResident
        {
            get => _currentResident;
            set
            {
                _currentResident = value;
                OnPropertyChanged(nameof(CurrentResident));
            }
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadResidentsAsync();
        }

        private async Task LoadResidentsAsync()
        {
            try
            {
                var residents = await _getResident.GetAllAsync();
                _allResidents.Clear();
                _residents.Clear();
                foreach (var resident in residents)
                {
                    _allResidents.Add(resident);
                    _residents.Add(resident);
                }
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading residents: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            OnPropertyChanged(nameof(SearchPlaceholderVisibility));
            ApplySearch();
        }

        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
        }

        private void ApplySearch()
        {
            var searchText = txtSearch?.Text?.Trim() ?? string.Empty;

            _residents.Clear();

            foreach (var resident in _allResidents)
            {
                if (string.IsNullOrEmpty(searchText) ||
                    (resident.Code?.Contains(searchText, StringComparison.OrdinalIgnoreCase) == true) ||
                    (resident.FirstName?.Contains(searchText, StringComparison.OrdinalIgnoreCase) == true) ||
                    (resident.LastName?.Contains(searchText, StringComparison.OrdinalIgnoreCase) == true) ||
                    (resident.MiddleName?.Contains(searchText, StringComparison.OrdinalIgnoreCase) == true))
                {
                    _residents.Add(resident);
                }
            }

            txtTotalCount.Text = _residents.Count.ToString();
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_currentResident.Code) ||
                    string.IsNullOrWhiteSpace(_currentResident.FirstName) ||
                    string.IsNullOrWhiteSpace(_currentResident.LastName))
                {
                    MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_isEditMode)
                {
                    await _updateResident.UpdateAsync(_currentResident);
                    MessageBox.Show("Resident updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    var newId = await _createResident.CreateAsync(_currentResident);
                    _currentResident.Rid = newId;
                    MessageBox.Show("Resident created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                ClearForm();
                await LoadResidentsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving resident: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private async void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadResidentsAsync();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgResidents.SelectedItem is ResidentModel selected)
            {
                CurrentResident = new ResidentModel
                {
                    Rid = selected.Rid,
                    Code = selected.Code,
                    FirstName = selected.FirstName,
                    LastName = selected.LastName,
                    MiddleName = selected.MiddleName,
                    Gender = selected.Gender,
                    DateOfBirth = selected.DateOfBirth,
                    CivilStatus = selected.CivilStatus
                };
                _isEditMode = true;
                OnPropertyChanged(nameof(ModeText));
            }
            else
            {
                MessageBox.Show("Please select a resident to edit.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgResidents.SelectedItem is ResidentModel selected)
            {
                var result = MessageBox.Show($"Are you sure you want to delete {selected.FirstName} {selected.LastName}?",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _deleteResident.DeleteAsync(selected.Rid);
                        MessageBox.Show("Resident deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadResidentsAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting resident: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a resident to delete.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ClearForm()
        {
            CurrentResident = new ResidentModel { DateOfBirth = DateTime.Now };
            _isEditMode = false;
            OnPropertyChanged(nameof(ModeText));
        }
    }
}