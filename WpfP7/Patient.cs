using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using WpfP7.Pages;

namespace WpfP7
{
    public class Patient : INotifyPropertyChanged
    {
        private int _id = 0;
        public int Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _name = "Имя пациента";
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _lastName = "Фамилия пациента";
        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _middleName = "Отчество пациента";
        public string MiddleName
        {
            get => _middleName;
            set
            {
                if (_middleName != value)
                {
                    _middleName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _birthday = "01.01.1990";
        public string Birthday
        {
            get => _birthday;
            set
            {
                if (_birthday != value)
                {
                    _birthday = value;
                    OnPropertyChanged();
                }
            }
        }

        private long _phoneNumber = 89001112233;
        public long PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (_phoneNumber != value)
                {
                    _phoneNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Age
        {
            get
            {
                if (DateTime.TryParse(Birthday, out DateTime birthDate))
                {
                    DateTime today = DateTime.Today;
                    int age = today.Year - birthDate.Year;
                    if (birthDate > today.AddYears(-age)) age--;
                    return age;
                }
                return 0;
            }
        }

        public string AdultStatus => Age >= 18 ? "совершеннолетний" : "несовершеннолетний";

        public string DaysSinceLastAppointment
        {
            get
            {
                if (AppointmentStories == null || !AppointmentStories.Any())
                    return "Первый прием в клинике";

                var lastAppointment = AppointmentStories
                    .Where(a => DateTime.TryParse(a.Date, out _))
                    .OrderByDescending(a => DateTime.Parse(a.Date))
                    .FirstOrDefault();

                if (lastAppointment != null && DateTime.TryParse(lastAppointment.Date, out DateTime lastDate))
                {
                    int days = (DateTime.Now - lastDate).Days;
                    return $"{days} дней с предыдущего приема";
                }

                return "Первый прием в клинике";
            }
        }
        public void UpdateAppointmentInfo()
        {
            OnPropertyChanged(nameof(DaysSinceLastAppointment));
        }


        private ObservableCollection<Appointment> _appointmentStories = new ObservableCollection<Appointment>();
        public ObservableCollection<Appointment> AppointmentStories
        {
            get => _appointmentStories;
            set
            {
                if (_appointmentStories != value)
                {
                    _appointmentStories = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}