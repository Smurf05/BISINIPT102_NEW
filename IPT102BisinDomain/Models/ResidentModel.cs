using System;
using System.ComponentModel;

namespace IPT102BisInDomain.Models
{
    public class ResidentModel : INotifyPropertyChanged
    {
        private int _rid;
        private string _code;
        private string _firstName;
        private string _lastName;
        private string _middleName;
        private string _gender;
        private DateTime _dateOfBirth = DateTime.Now;
        private string _civilStatus;

        public int Rid
        {
            get => _rid;
            set { _rid = value; OnPropertyChanged(nameof(Rid)); }
        }

        public string Code
        {
            get => _code;
            set { _code = value; OnPropertyChanged(nameof(Code)); }
        }

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        public string MiddleName
        {
            get => _middleName;
            set { _middleName = value; OnPropertyChanged(nameof(MiddleName)); }
        }

        public string Gender
        {
            get => _gender;
            set { _gender = value; OnPropertyChanged(nameof(Gender)); }
        }

        public DateTime DateOfBirth
        {
            get => _dateOfBirth;
            set { _dateOfBirth = value; OnPropertyChanged(nameof(DateOfBirth)); }
        }

        public string CivilStatus
        {
            get => _civilStatus;
            set { _civilStatus = value; OnPropertyChanged(nameof(CivilStatus)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}