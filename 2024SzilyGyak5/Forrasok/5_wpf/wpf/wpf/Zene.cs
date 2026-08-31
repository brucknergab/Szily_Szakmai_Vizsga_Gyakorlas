using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace wpf
{
    public class Zene : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _eloado;
        public string Eloado
        {
            get => _eloado;
            set
            {
                _eloado = value;
                OnPropertyChanged(nameof(Eloado));
            }
        }

        private string _cim;
        public string Cim
        {
            get => _cim;
            set
            {
                _cim = value;
                OnPropertyChanged(nameof(Cim));
            }
        }


        private int _hossz;
        public int Hossz
        {
            get => _hossz;
            set
            {
                _hossz = value;
                OnPropertyChanged(nameof(Hossz));
            }
        }

        private int _toplista;
        public int Toplista
        {
            get => _toplista;
            set
            {
                _toplista = value;
                OnPropertyChanged(nameof(Toplista));
            }
        }


    }
}