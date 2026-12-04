using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Football_sim
{
    public partial class OknoPrzedmeczowe : Window
    {
        private Druzyna _gosp;
        private Druzyna _gosc;
        private bool _sortowanieAZ = false;
        private bool _czyZaladowano = false;

        public OknoPrzedmeczowe(Druzyna gosp, Druzyna gosc)
        {
            InitializeComponent();
            _gosp = gosp;
            _gosc = gosc;

            txtNazwaGosp.Text = _gosp.Nazwa;
            txtNazwaGosc.Text = _gosc.Nazwa;
            txtTrenerGosp.Text = _gosp.Trener != null ? $"Trener: {_gosp.Trener.Imie} {_gosp.Trener.Nazwisko}" : "Brak trenera";
            txtTrenerGosc.Text = _gosc.Trener != null ? $"Trener: {_gosc.Trener.Imie} {_gosc.Trener.Nazwisko}" : "Brak trenera";

            // Obsługa kolizji kolorów strojów i ładowanie herbów
            string kolGosp = _gosp.KolorDomowy;
            string kolGosc = _gosp.Equals(_gosc) ? _gosc.KolorWyjazdowy : _gosc.KolorDomowy;

            var brushGosp = UiHelper.ZamienTekstNaKolor(kolGosp);
            headerGosp1.Fill = brushGosp;
            headerGosp2.Fill = brushGosp;
            txtNazwaGosp.Foreground = UiHelper.KolorTekstuNaTle(kolGosp);

            var brushGosc = UiHelper.ZamienTekstNaKolor(kolGosc);
            headerGosc1.Fill = brushGosc;
            headerGosc2.Fill = brushGosc;
            txtNazwaGosc.Foreground = UiHelper.KolorTekstuNaTle(kolGosc);

            imgHerbGosp.Source = UiHelper.ZaladujHerb(_gosp.Herb);
            imgHerbGosc.Source = UiHelper.ZaladujHerb(_gosc.Herb);

            sliderStylGosp.Value = _gosp.StylGry;
            sliderStylGosc.Value = _gosc.StylGry;
            txtStylGosp.Text = $"Styl gry (0-Def / 100-Ofe): {_gosp.StylGry}";
            txtStylGosc.Text = $"Styl gry (0-Def / 100-Ofe): {_gosc.StylGry}";

            _czyZaladowano = true;
            OdswiezListy();
        }

        // Sortowanie i odświeżanie list składów
        private void OdswiezListy()
        {
            if (_sortowanieAZ)
            {
                _gosp.Zawodnicy.Sort(new SortowanieAlfabetyczne());
                _gosc.Zawodnicy.Sort(new SortowanieAlfabetyczne());
                btnSortuj.Content = "SORTUJ POZYCJAMI";
            }
            else
            {
                _gosp.Zawodnicy.Sort();
                _gosc.Zawodnicy.Sort();
                btnSortuj.Content = "SORTUJ A-Z";
            }

            listSkladGosp.ItemsSource = null;
            listSkladGosp.ItemsSource = _gosp.Zawodnicy;
            listSkladGosc.ItemsSource = null;
            listSkladGosc.ItemsSource = _gosc.Zawodnicy;
        }

        private void BtnSortuj_Click(object sender, RoutedEventArgs e)
        {
            _sortowanieAZ = !_sortowanieAZ;
            OdswiezListy();
        }

        // Podgląd kart zawodników i trenerów
        private void ListSkladGosp_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listSkladGosp.SelectedItem is Zawodnik z)
                txtSzczegolyGosp.Text = z.PobierzSzczegoly();
        }

        private void ListSkladGosc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listSkladGosc.SelectedItem is Zawodnik z)
                txtSzczegolyGosc.Text = z.PobierzSzczegoly();
        }

        private void TxtTrenerGosp_Click(object sender, MouseButtonEventArgs e)
        {
            if (_gosp.Trener != null)
                txtSzczegolyGosp.Text = _gosp.Trener.PobierzSzczegoly();
        }

        private void TxtTrenerGosc_Click(object sender, MouseButtonEventArgs e)
        {
            if (_gosc.Trener != null)
                txtSzczegolyGosc.Text = _gosc.Trener.PobierzSzczegoly();
        }

        // Zmiana taktyki i formy na żywo
        private void SliderStylGosp_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_czyZaladowano) return;
            _gosp.StylGry = (int)sliderStylGosp.Value;
            txtStylGosp.Text = $"Styl gry (0-Def / 100-Ofe): {_gosp.StylGry}";
        }

        private void SliderStylGosc_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_czyZaladowano) return;
            _gosc.StylGry = (int)sliderStylGosc.Value;
            txtStylGosc.Text = $"Styl gry (0-Def / 100-Ofe): {_gosc.StylGry}";
        }

        private void SliderFormaGosp_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_czyZaladowano) return;
            int val = (int)sliderFormaGosp.Value;
            txtFormaGosp.Text = $"Forma (-10 do +10): {(val > 0 ? "+" : "")}{val}";
            foreach (var z in _gosp.Zawodnicy)
                if (z is IReagujacyNaForme r) r.ZaktualizujForme(val);
            OdswiezListy();
        }

        private void SliderFormaGosc_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_czyZaladowano) return;
            int val = (int)sliderFormaGosc.Value;
            txtFormaGosc.Text = $"Forma (-10 do +10): {(val > 0 ? "+" : "")}{val}";
            foreach (var z in _gosc.Zawodnicy)
                if (z is IReagujacyNaForme r) r.ZaktualizujForme(val);
            OdswiezListy();
        }

        private void BtnPowrot_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnRozpocznij_Click(object sender, RoutedEventArgs e)
        {
            var okno3 = new OknoMeczu(_gosp, _gosc);
            this.Hide();
            okno3.ShowDialog();

            if (okno3.CzyMeczRozpoczety)
                this.Close();
            else
                this.Show();
        }
    }
}