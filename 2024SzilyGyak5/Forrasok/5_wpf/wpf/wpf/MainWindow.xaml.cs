using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ObservableCollection<Zene> ZeneLista { get; set;} = new ObservableCollection<Zene>();
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            Beolvasas(@"szamlista.csv");
        }

        private Zene _kivalaszottzene;
        public Zene Kivalasztottzene
        {
            get => _kivalaszottzene;
            set
            {
                _kivalaszottzene = value;
                OnPropertyChanged(nameof(Kivalasztottzene));
            }
        }

        public void MaxHosszGomb(object sender, RoutedEventArgs e)
        {
            Zene LeghosszabbZene = ZeneLista.OrderByDescending(z => z.Hossz).First();
            MaxHosszKiiratas.Text = $"Max hossz:  {LeghosszabbZene.Hossz}";
        }


        public void Beolvasas(string fajlnev)
        {
            var sorok = File.ReadAllLines(fajlnev).Skip(1);

            foreach (var line in sorok)
            {
                var adatok = line.Split(';');

                ZeneLista.Add(new Zene
                {
                    Eloado = adatok[0],
                    Cim = adatok[1],
                    Hossz = int.Parse(adatok[2]),
                    Toplista = int.Parse(adatok[3])
                });   
            }
        }
    }
}