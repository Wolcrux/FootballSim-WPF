using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Football_sim
{
    public static class UiHelper
    {
        // Ładowanie herbu z folderu Herby
        public static ImageSource? ZaladujHerb(string? nazwaPliku)
        {
            if (string.IsNullOrWhiteSpace(nazwaPliku)) return null;

            string sciezka = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Herby", nazwaPliku);
            if (!File.Exists(sciezka)) return null;

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(sciezka, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }

        // Mapowanie nazwy koloru na pędzel WPF
        public static Brush ZamienTekstNaKolor(string? nazwa)
        {
            if (string.IsNullOrWhiteSpace(nazwa)) return new SolidColorBrush(Color.FromRgb(100, 116, 139));
            return nazwa.ToLower() switch
            {
                "biały" => new SolidColorBrush(Color.FromRgb(226, 232, 240)),
                "zielony" => new SolidColorBrush(Color.FromRgb(22, 163, 74)),
                "czerwony" => new SolidColorBrush(Color.FromRgb(220, 38, 38)),
                "niebieski" => new SolidColorBrush(Color.FromRgb(37, 99, 235)),
                "błękitny" => new SolidColorBrush(Color.FromRgb(56, 189, 248)),
                "żółty" => new SolidColorBrush(Color.FromRgb(250, 204, 21)),
                "czarny" => new SolidColorBrush(Color.FromRgb(24, 24, 27)),
                "granatowy" => new SolidColorBrush(Color.FromRgb(30, 58, 138)),
                "brązowy" => new SolidColorBrush(Color.FromRgb(146, 64, 14)),
                "fioletowy" => new SolidColorBrush(Color.FromRgb(147, 51, 234)),
                "różowy" => new SolidColorBrush(Color.FromRgb(236, 72, 153)),
                _ => new SolidColorBrush(Color.FromRgb(100, 116, 139))
            };
        }

        // Dobór kontrastowego koloru tekstu na tle barw drużyny
        public static Brush KolorTekstuNaTle(string? nazwaKoloru)
        {
            if (string.IsNullOrWhiteSpace(nazwaKoloru)) return Brushes.White;
            string k = nazwaKoloru.ToLower();
            if (k == "biały" || k == "żółty" || k == "błękitny")
                return new SolidColorBrush(Color.FromRgb(17, 24, 39));
            return Brushes.White;
        }
    }
}