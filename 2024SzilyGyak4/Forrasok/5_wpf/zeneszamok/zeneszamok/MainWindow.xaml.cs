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

namespace zeneszamok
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

        public ObservableCollection<Zene> ZenekListaja { get; set; } = new ObservableCollection<Zene>();
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            Beolvasas(@"szamlista.csv");
        }

        private Zene _kivalasztottZene;
        public Zene KivalasztottZene
        {
            get => _kivalasztottZene;
            set
            {
                _kivalasztottZene = value;
                OnPropertyChanged(nameof(KivalasztottZene));
            }
        }




        public void Max_Hossz_Gomb(object sender, RoutedEventArgs e)
        {
            Zene LeghosszabbZene = ZenekListaja.OrderByDescending(z => z.Hossz).First();
            Kiiras.Text = $"Max hossz: {LeghosszabbZene.Hossz}";
        }



        private void Beolvasas(string fajlNev)
        {
            string[] sorok = File.ReadAllLines(fajlNev);

            foreach (var line in sorok)
            {
                var adatok = line.Split(';');

                try
                {
                    ZenekListaja.Add(new Zene
                    {
                        Eloado = adatok[0],
                        Cim = adatok[1],
                        Hossz = int.Parse(adatok[2]),
                        Toplista = int.Parse(adatok[3])
                    });
                }
                catch
                {

                }
            }
        }
    }
}