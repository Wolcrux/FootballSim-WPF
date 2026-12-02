using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Football_sim
{
    public abstract class CzlonekKlubu
    {
        private string _nazwisko;
        private int? _wiek;

        public string Imie { get; set; }

        public string Nazwisko
        {
            get => _nazwisko;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nazwisko nie może być puste.");
                _nazwisko = value;
            }
        }

        public int? Wiek
        {
            get => _wiek;
            set
            {
                if (value.HasValue && (value.Value < 15 || value.Value > 90))
                    throw new ArgumentOutOfRangeException(nameof(Wiek), "Wiek musi mieścić się w przedziale 15–90 lat.");
                _wiek = value;
            }
        }

        public string Kraj { get; set; }

        public virtual string PobierzSzczegoly()
        {
            string pelneWywolanie = string.IsNullOrWhiteSpace(Imie) ? Nazwisko : $"{Imie} {Nazwisko}";
            string pochodzenie = string.IsNullOrWhiteSpace(Kraj) ? "Nieznany" : Kraj;
            string wiekTekst = Wiek.HasValue ? $"{Wiek} lat" : "brak danych";

            return $"{pelneWywolanie} ({pochodzenie}, {wiekTekst})";
        }
    }
}