using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using WpfApp_HW19.Models;

namespace WpfApp_HW19.ViewModels
{
    internal class MainWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;


        void OnPropertyChanged([CallerMemberName]string propertyName=null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private float number1;
        public float Number1
        {
            get => number1;
            set
            {
                if (number1 != value)
                {
                    number1 = value;
                    OnPropertyChanged();
                }

            }
        }

        private float number2;
        public float Number2
        {
            get => number2;
            set
            {
                number2 = value;
                OnPropertyChanged();
            }
        }

        public System.Windows.Input.ICommand CalculateLengthsCommand { get; }

        private void OnCalculateLengthExecute(object parameter)
        {
            Number2 = Circle.CalcLength(Number1);
        }

        private bool CanCalculateLengthExecute(object parameter)
        {
            if (Number1 > 0)
            {
                return true;
            }
            return false;
        }

        public MainWindowViewModel()
        {
            CalculateLengthsCommand = new RelayCommand(OnCalculateLengthExecute, CanCalculateLengthExecute);
        }
    }
}
