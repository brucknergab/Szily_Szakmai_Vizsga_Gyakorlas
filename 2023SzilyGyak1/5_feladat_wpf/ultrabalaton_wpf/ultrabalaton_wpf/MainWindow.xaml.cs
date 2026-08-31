using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Printing;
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

namespace ultrabalaton_wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _fileNev = @"futok.txt";
        public ObservableCollection<Futo> FutokLista { get; set; } = new ObservableCollection<Futo>();
        public MainWindow()
        {
            InitializeComponent();
            FilebolOlvasas(_fileNev);
            this.DataContext = this;
        }

        private Futo _kivalasztottFuto;
        public Futo KivalasztottFuto
        {
            get => _kivalasztottFuto;
            set
            {
                _kivalasztottFuto = value;
                OnPropertyChanged(nameof(KivalasztottFuto));
            }
        }


        private void FilebolOlvasas(string FajlNev)
        {
            _fileNev = FajlNev;

            foreach (var line in File.ReadLines(FajlNev))
            {
                string[] FutoAdatai = line.Split(';');

                bool nevOk = !string.IsNullOrWhiteSpace(FutoAdatai[0]);
                bool idoOk = double.TryParse(FutoAdatai[1].Trim(), out double JoIdo);
                bool szazalekOk = int.TryParse(FutoAdatai[2].Trim(), out int JoSzazalek);

                if (nevOk && idoOk && szazalekOk)
                {
                    FutokLista.Add(new Futo
                    {
                        Nev = FutoAdatai[0],
                        Ido = JoIdo,
                        Percent = JoSzazalek
                    });
                }
                else
                {
                    MessageBox.Show($"Hiba a következő sorban: {line}");
                }

            }

        }

        private void LeggyorsabbFuto_Katt(object sender, RoutedEventArgs e)
        {
            bool VaneBefejezett = FutokLista.Any(f => f.Percent == 100);

            if (FutokLista.Count() != 0 && VaneBefejezett)
            {
                Futo LeggyorsabbFuto = FutokLista.Where(f => f.Percent == 100).OrderBy(f => f.Ido).FirstOrDefault();

                legjobbfuto_neve.Text = LeggyorsabbFuto.Nev;
                legjobbfuto_ideje.Text = $"{LeggyorsabbFuto.Ido} óra";

            }
            else if (VaneBefejezett)
            {
                MessageBox.Show("Senki nem fejezte be a futamot!");
            }
            else
            {
                MessageBox.Show("Senki nem fejezte be a futamot!");
            }


        }




    }
}