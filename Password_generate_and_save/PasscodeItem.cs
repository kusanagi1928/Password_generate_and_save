using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Password_generate_and_save
{
    public class PasscodeItem : INotifyPropertyChanged
    {
        private string _passcode = "";
        public string Passcode
        {
            get => _passcode;
            set { _passcode = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayPasscode)); }
        }

        private string _memo = "";
        public string Memo
        {
            get  => _memo;
            set { _memo = value; OnPropertyChanged(); }
        }

        private bool _isVisible = false;
        public bool IsVisible
        {
            get => _isVisible;
            set { _isVisible = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayPasscode)); }
        }

        public string DisplayPasscode => IsVisible ? Passcode : "********";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
