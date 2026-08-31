using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace wpf
{
    public class Szamok : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _zenesz;
        public string Zenesz
        {
            get => _zenesz;
            set
            {
                _zenesz = value;
                OnPropertyChanged(nameof(Zenesz));
            }
        }
        private string _zenecim;
        public string ZeneCim
        {
            get => _zenecim;
            set
            {
                _zenecim = value;
                OnPropertyChanged(nameof(ZeneCim));
            }
        }


        private int _zeneHossz;
        public int ZeneHossz
        {
            get => _zeneHossz;
            set
            {
                _zeneHossz = value;
                OnPropertyChanged(nameof(ZeneHossz));
            }
        }

        private int _top;
        public int Top
        {
            get => _top;
            set
            {
                _top = value;
                OnPropertyChanged(nameof(Top));
            }
        }


    }
}