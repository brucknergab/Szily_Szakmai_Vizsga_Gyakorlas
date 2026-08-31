using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;
using ultrabalaton_wpf;

namespace ultrabalaton_wpf
{
    public class Futo : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private string _nev;


        public string Nev
        {
            get => _nev;
            set
            {
                _nev = value;
                OnPropertyChanged(nameof(Nev));
            }
        }

        private double _ido;

        public double Ido
        {
            get => _ido;
            set
            {
                _ido = value;
                OnPropertyChanged(nameof(Ido));
            }
        }

        private int _percent;
        public int Percent
        {
            get => _percent;
            set
            {
                _percent = value;
                OnPropertyChanged(nameof(Percent));
            }
        }


    }
}