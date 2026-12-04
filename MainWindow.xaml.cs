using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace Football_sim
{
    public partial class MainWindow : Window
    {
        private List<Druzyna> _bazaDruzyn = new List<Druzyna>();
        private int _indeksGosp = 0;
        private int _indeksGosc = 1;
        private bool _sortowanieOvr = false;

        public MainWindow()
        {
            InitializeComponent();
            WczytajDaneZJson();
            SortujDruzyny();
            OdswiezWidok();
        }

        // Odczyt bazy drużyn z pliku JSON
        private void WczytajDaneZJson()
        {
            try
            {
                if (!File.Exists("druzyny.json"))
                {
                    MessageBox.Show("Brak pliku druzyny.json!", "Błąd");
                    return;
                }

                string jsonString = File.ReadAllText("druzyny.json");
                var opcje = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                _bazaDruzyn = JsonSerializer.Deserialize<List<Druzyna>>(jsonString, opcje) ?? new List<Druzyna>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas wczytywania danych:\n{ex.Message}", "Błąd walidacji");
            }
        }

        // Sortowanie listy klubów (A-Z lub wg średniej siły)
        private void SortujDruzyny()
        {
            if (_sortowanieOvr)
            {
                _bazaDruzyn = _bazaDruzyn
                    .OrderByDescending(d => (d.aATK + d.aPOM + d.aOBR) / 3.0)
                    .ToList();
                btnSortujDruzyny.Content = "SORTUJ: A-Z";
            }
            else
            {
                _bazaDruzyn = _bazaDruzyn
                    .OrderBy(d => d.Nazwa)
                    .ToList();
                btnSortujDruzyny.Content = "SORTUJ: WG SIŁY (OVR)";
            }
        }

        private void BtnSortujDruzyny_Click(object sender, RoutedEventArgs e)
        {
            _sortowanieOvr = !_sortowanieOvr;
            SortujDruzyny();
            _indeksGosp = 0;
            _indeksGosc = _bazaDruzyn.Count > 1 ? 1 : 0;
            OdswiezWidok();
        }

        // Wyliczanie oceny gwiazdkowej drużyny
        private string GenerujGwiazdki(Druzyna d)
        {
            double ovr = (d.aATK + d.aPOM + d.aOBR) / 3.0;
            if (ovr >= 85) return "★★★★★";
            if (ovr >= 80) return "★★★★☆";
            if (ovr >= 75) return "★★★☆☆";
            if (ovr >= 70) return "★★☆☆☆";
            return "★☆☆☆☆";
        }

        private void OdswiezWidok()
        {
            if (_bazaDruzyn.Count < 2) return;

            var gosp = _bazaDruzyn[_indeksGosp];
            var gosc = _bazaDruzyn[_indeksGosc];

            txtNazwaGosp.Text = gosp.Nazwa;
            txtStatGosp.Text = $"ATK: {gosp.aATK:F0}  |  POM: {gosp.aPOM:F0}  |  OBR: {gosp.aOBR:F0}";
            txtGwiazdkiGosp.Text = GenerujGwiazdki(gosp);
            imgHerbGosp.Source = UiHelper.ZaladujHerb(gosp.Herb);

            txtNazwaGosc.Text = gosc.Nazwa;
            txtStatGosc.Text = $"ATK: {gosc.aATK:F0}  |  POM: {gosc.aPOM:F0}  |  OBR: {gosc.aOBR:F0}";
            txtGwiazdkiGosc.Text = GenerujGwiazdki(gosc);
            imgHerbGosc.Source = UiHelper.ZaladujHerb(gosc.Herb);
        }

        private void BtnGospLewo_Click(object sender, RoutedEventArgs e) { _indeksGosp = (_indeksGosp - 1 + _bazaDruzyn.Count) % _bazaDruzyn.Count; OdswiezWidok(); }
        private void BtnGospPrawo_Click(object sender, RoutedEventArgs e) { _indeksGosp = (_indeksGosp + 1) % _bazaDruzyn.Count; OdswiezWidok(); }
        private void BtnGoscLewo_Click(object sender, RoutedEventArgs e) { _indeksGosc = (_indeksGosc - 1 + _bazaDruzyn.Count) % _bazaDruzyn.Count; OdswiezWidok(); }
        private void BtnGoscPrawo_Click(object sender, RoutedEventArgs e) { _indeksGosc = (_indeksGosc + 1) % _bazaDruzyn.Count; OdswiezWidok(); }

        private void BtnZatwierdz_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_indeksGosp == _indeksGosc)
                    throw new NiedozwolonyMeczException("Nie możesz wybrać dwóch takich samych drużyn!");

                // Kopia składów przed przejściem do taktyki
                Druzyna klonGosp = (Druzyna)_bazaDruzyn[_indeksGosp].Clone();
                Druzyna klonGosc = (Druzyna)_bazaDruzyn[_indeksGosc].Clone();

                var okno2 = new OknoPrzedmeczowe(klonGosp, klonGosc);
                this.Hide();
                okno2.ShowDialog();
                this.Show();
            }
            catch (NiedozwolonyMeczException ex)
            {
                MessageBox.Show(ex.Message, "Niedozwolony mecz", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}