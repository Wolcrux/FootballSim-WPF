using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace Football_sim
{
    public partial class OknoMeczu : Window
    {
        private SilnikMeczowy _silnik;
        private DispatcherTimer _timer = new DispatcherTimer();
        private int _minuta = 0;
        private int _goleGosp = 0;
        private int _goleGosc = 0;
        private bool _koniecMeczu = false;

        public bool CzyMeczRozpoczety { get; private set; } = false;

        public OknoMeczu(Druzyna gosp, Druzyna gosc)
        {
            InitializeComponent();

            txtNazwaGosp.Text = gosp.Nazwa;
            txtNazwaGosc.Text = gosc.Nazwa;

            string kolGosp = gosp.KolorDomowy;
            string kolGosc = gosp.Equals(gosc) ? gosc.KolorWyjazdowy : gosc.KolorDomowy;

            var brushGosp = UiHelper.ZamienTekstNaKolor(kolGosp);
            headerGosp1.Fill = brushGosp;
            headerGosp2.Fill = brushGosp;
            txtNazwaGosp.Foreground = UiHelper.KolorTekstuNaTle(kolGosp);

            var brushGosc = UiHelper.ZamienTekstNaKolor(kolGosc);
            headerGosc1.Fill = brushGosc;
            headerGosc2.Fill = brushGosc;
            txtNazwaGosc.Foreground = UiHelper.KolorTekstuNaTle(kolGosc);

            imgHerbGosp.Source = UiHelper.ZaladujHerb(gosp.Herb);
            imgHerbGosc.Source = UiHelper.ZaladujHerb(gosc.Herb);

            try
            {
                _silnik = new SilnikMeczowy(gosp, gosc);
            }
            catch (NiedozwolonyMeczException ex)
            {
                MessageBox.Show(ex.Message, "Błąd meczu");
                this.Close();
                return;
            }

            _timer.Interval = TimeSpan.FromMilliseconds(150);
            _timer.Tick += Timer_Tick;
        }

        private void BtnPowrot_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            if (_koniecMeczu)
            {
                this.Close();
                return;
            }

            CzyMeczRozpoczety = true;
            btnPowrot.Visibility = Visibility.Collapsed;
            btnStart.Visibility = Visibility.Collapsed;
            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _minuta++;
            txtMinuta.Text = $"{_minuta}'";
            progressMecz.Value = _minuta;

            RaportMinuty raport = _silnik.SymulujMinute(_minuta);

            if (raport.GolGosp) _goleGosp++;
            if (raport.GolGosc) _goleGosc++;

            if (raport.GolGosp || raport.GolGosc)
            {
                txtWynik.Text = $"{_goleGosp} : {_goleGosc}";
                txtWynik.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 127));
            }
            else
            {
                txtWynik.Foreground = new SolidColorBrush(Color.FromRgb(17, 24, 39));
            }

            for (int i = raport.KomunikatyGosp.Count - 1; i >= 0; i--)
                listWydarzeniaGosp.Items.Insert(0, raport.KomunikatyGosp[i]);

            for (int i = raport.KomunikatyGosc.Count - 1; i >= 0; i--)
                listWydarzeniaGosc.Items.Insert(0, raport.KomunikatyGosc[i]);

            if (_minuta >= 90)
            {
                _timer.Stop();
                _koniecMeczu = true;
                txtMinuta.Text = "KONIEC MECZU";
                btnStart.Content = "ZAKOŃCZ SYMULACJĘ";
                btnStart.Visibility = Visibility.Visible;
            }
        }
    }
}