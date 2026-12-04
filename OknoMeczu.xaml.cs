using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace Football_sim
{
    public partial class OknoMeczu : Window
    {
        private readonly Druzyna _gosp;
        private readonly Druzyna _gosc;
        private SilnikMeczowy _silnik;
        private DispatcherTimer _timer = new DispatcherTimer();
        private int _minuta = 0;
        private int _goleGosp = 0;
        private int _goleGosc = 0;
        private bool _koniecMeczu = false;

        // Chronologiczny zapis przebiegu meczu (od 1' do 90')
        private readonly List<string> _przebiegGosp = new List<string>();
        private readonly List<string> _przebiegGosc = new List<string>();

        public bool CzyMeczRozpoczety { get; private set; } = false;

        public OknoMeczu(Druzyna gosp, Druzyna gosc)
        {
            InitializeComponent();

            _gosp = gosp;
            _gosc = gosc;

            txtNazwaGosp.Text = gosp.Nazwa;
            txtNazwaGosc.Text = gosc.Nazwa;

            // Obsługa kolizji kolorów strojów i ładowanie herbów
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

            // Inicjalizacja silnika meczowego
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

        // Symulacja kolejnej minuty spotkania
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

            // Zapis chronologiczny do raportu JSON
            _przebiegGosp.AddRange(raport.KomunikatyGosp);
            _przebiegGosc.AddRange(raport.KomunikatyGosc);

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
                btnZapiszRaport.Visibility = Visibility.Visible;
            }
        }

        // Eksport raportu meczu do pliku JSON
        private void BtnZapiszRaport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Title = "Zapisz raport z meczu",
                Filter = "Plik JSON (*.json)|*.json",
                FileName = $"Raport_{_gosp.Nazwa}_vs_{_gosc.Nazwa}_{DateTime.Now:yyyyMMdd_HHmm}.json"
            };

            if (dialog.ShowDialog() == true)
            {
                var raport = new
                {
                    Data = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                    Wynik = $"{_gosp.Nazwa} {_goleGosp} : {_goleGosc} {_gosc.Nazwa}",
                    Gospodarz = new
                    {
                        _gosp.Nazwa,
                        _gosp.StylGry,
                        Sklad = _gosp.Zawodnicy.Select(z => new
                        {
                            z.Imie,
                            z.Nazwisko,
                            z.Pozycja,
                            z.OVR
                        })
                    },
                    Gosc = new
                    {
                        _gosc.Nazwa,
                        _gosc.StylGry,
                        Sklad = _gosc.Zawodnicy.Select(z => new
                        {
                            z.Imie,
                            z.Nazwisko,
                            z.Pozycja,
                            z.OVR
                        })
                    },
                    PrzebiegGospodarz = _przebiegGosp,
                    PrzebiegGosc = _przebiegGosc
                };

                var opcje = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                try
                {
                    string json = JsonSerializer.Serialize(raport, opcje);
                    File.WriteAllText(dialog.FileName, json);
                    MessageBox.Show("Raport meczu został zapisany!", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Nie udało się zapisać raportu: {ex.Message}", "Błąd zapisu", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}