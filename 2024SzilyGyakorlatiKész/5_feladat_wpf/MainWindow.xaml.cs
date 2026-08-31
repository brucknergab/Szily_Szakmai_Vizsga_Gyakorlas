using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _5_feladat_wpf
{
    public partial class MainWindow : Window
    {
        private List<Dal> dalok;

        public MainWindow()
        {
            InitializeComponent();
            AdatokBeolvasasa();
        }

        private void AdatokBeolvasasa()
        {
            dalok = new List<Dal>();
            if (File.Exists("szamlista.csv"))
            {
                // A skip(1) kihagyja a fejlécet
                var sorok = File.ReadAllLines("szamlista.csv").Skip(1);
                foreach (var sor in sorok)
                {
                    var adatok = sor.Split(';');
                    if (adatok.Length >= 4)
                    {
                        dalok.Add(new Dal
                        {
                            Eloado = adatok[0],
                            Cim = adatok[1],
                            Mufaj = adatok[2],
                            HosszMasodpercben = int.Parse(adatok[3])
                        });
                    }
                }
                
                // Lista adatkötése
                lstDalok.ItemsSource = dalok;
            }
            else
            {
                MessageBox.Show("A szamlista.csv nem található!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void lstDalok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Amikor kiválasztunk egy dalt (vagy a gomb rákattint), 
            // beállítjuk a DataContext-et az adatkötés működéséhez
            if (lstDalok.SelectedItem is Dal kivalasztottDal)
            {
                pnlReszletek.DataContext = kivalasztottDal;
            }
        }

        private void btnLeghosszabb_Click(object sender, RoutedEventArgs e)
        {
            if (dalok != null && dalok.Any())
            {
                // Kiválasztja a leghosszabb dalt (a vizsga "legjobb idejű futó" logikájának megfelelően)
                var leghosszabb = dalok.OrderByDescending(d => d.HosszMasodpercben).First();
                
                // Módosítja a ListBox kijelölését, amire a SelectionChanged esemény reagál a megjelenítéssel
                lstDalok.SelectedItem = leghosszabb;
                lstDalok.ScrollIntoView(leghosszabb);
            }
        }
    }
}