using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace WpfP7.Pages
{
    public partial class LoginPage : Page
    {
        private Doctor _currentDoctor = new Doctor();

        public Doctor CurrentDoctor
        {
            get => _currentDoctor;
            set
            {
                _currentDoctor = value;
                OnPropertyChanged(nameof(CurrentDoctor));
            }
        }

        public LoginPage()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(DoctorIdTextBox))
            {
                MessageBox.Show("Заполните ID");
                return;
            }
            if (string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Заполните пароль");
                return;
            }
            if (int.TryParse(DoctorIdTextBox.Text, out int doctorId))
            {
                string fileName = $"D_{doctorId}.json";
                if (File.Exists(fileName))
                {
                    string jsonString = File.ReadAllText(fileName);
                    Doctor loadedDoctor = JsonSerializer.Deserialize<Doctor>(jsonString);

                    if (loadedDoctor != null && loadedDoctor.Password == PasswordBox.Password)
                    {
                        NavigationService.Navigate(new MainUserPage(loadedDoctor));
                        return;
                    }
                }
            }

            MessageBox.Show("Неверный ID или пароль");
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}