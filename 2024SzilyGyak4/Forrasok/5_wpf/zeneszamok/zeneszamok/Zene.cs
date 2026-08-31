using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace zeneszamok
{
    public class Zene : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _eloado;
        public string Eloado
        {
            get => _eloado;
            set
            {
                _eloado = value; // Ez hiányzott!
                OnPropertyChanged(nameof(Eloado));
            }
        }

        private string _cim;
        public string Cim
        {
            get => _cim;
            set
            {
                _cim = value; // Ez hiányzott!
                OnPropertyChanged(nameof(Cim));
            }
        }

        private int _hossz;
        public int Hossz
        {
            get => _hossz;
            set
            {
                _hossz = value; // Ez hiányzott!
                OnPropertyChanged(nameof(Hossz));
            }
        }

        private int _toplista;
        public int Toplista
        {
            get => _toplista;
            set
            {
                _toplista = value; // Ez hiányzott!
                OnPropertyChanged(nameof(Toplista));
            }
        }
    }
}