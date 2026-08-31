using System.Collections.ObjectModel;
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
        public ObservableCollection<Szamok> ZeneSzamokListaja { get; set; } = new ObservableCollection<Szamok>();
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            Fajlbeolvasas(@"szamlista.csv");
        }

        private Szamok _kivalasztottSzam;
        public Szamok KivalasztottSzam
        {
            get => _kivalasztottSzam;
            set
            {
                _kivalasztottSzam = value;
                OnPropertyChanged(nameof(KivalasztottSzam));
            }
        }

        public void LeghosszZeneMetodus(object sender, RoutedEventArgs e)
        {
            int leghosszSzam = ZeneSzamokListaja.OrderByDescending(z => z.ZeneHossz).First().ZeneHossz;

            LegHosszHossz.Text = $"Max hossz: {leghosszSzam} mp";
        }

        public void Fajlbeolvasas(string fajlneve)
        {
            string[] sorok = File.ReadAllLines(fajlneve);
            foreach (var sor in sorok.Skip(1))
            {
                string[] adatok = sor.Split(';');

                ZeneSzamokListaja.Add(new Szamok
                {
                    Zenesz = adatok[0],
                    ZeneCim = adatok[1],
                    ZeneHossz = int.Parse(adatok[2]),
                    Top = int.Parse(adatok[3])
                });

            }


        }

    }
}