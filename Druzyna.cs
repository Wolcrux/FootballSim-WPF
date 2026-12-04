using System;
using System.Collections.Generic;
using System.Linq;

namespace Football_sim
{
    public class Druzyna : ICloneable, IEquatable<Druzyna>
    {
        private string _nazwa;
        private int _stylGry;

        public string Nazwa
        {
            get => _nazwa;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nazwa drużyny nie może być pusta.");
                _nazwa = value;
            }
        }

        public int StylGry
        {
            get => _stylGry;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentOutOfRangeException(nameof(StylGry), "Styl gry musi być z zakresu 0–100.");
                _stylGry = value;
            }
        }

        public Trener Trener { get; set; }
        public string KolorDomowy { get; set; }
        public string KolorWyjazdowy { get; set; }
        public string Herb { get; set; }
        public List<Zawodnik> Zawodnicy { get; set; } = new List<Zawodnik>();

        // Średnie statystyki drużyny i formacji
        public double aOVR => Zawodnicy.Any() ? Zawodnicy.Average(z => z.OVR) : 0;
        public double aATK => Zawodnicy.Any(z => z.Pozycja == "Napastnik") ? Zawodnicy.Where(z => z.Pozycja == "Napastnik").Average(z => z.OVR) : 0;
        public double aPOM => Zawodnicy.Any(z => z.Pozycja == "Pomocnik") ? Zawodnicy.Where(z => z.Pozycja == "Pomocnik").Average(z => z.OVR) : 0;
        public double aOBR => Zawodnicy.Any(z => z.Pozycja == "Obrońca" || z.Pozycja == "Bramkarz") ? Zawodnicy.Where(z => z.Pozycja == "Obrońca" || z.Pozycja == "Bramkarz").Average(z => z.OVR) : 0;

        // Głęboka kopia drużyny i składów
        public object Clone()
        {
            Druzyna kopia = (Druzyna)this.MemberwiseClone();
            kopia.Zawodnicy = new List<Zawodnik>();
            foreach (var zaw in this.Zawodnicy)
            {
                kopia.Zawodnicy.Add(new Zawodnik
                {
                    Imie = zaw.Imie,
                    Nazwisko = zaw.Nazwisko,
                    Wiek = zaw.Wiek,
                    Kraj = zaw.Kraj,
                    OVR = zaw.OVR,
                    BazowyOVR = zaw.OVR,
                    Pozycja = zaw.Pozycja,
                    LepszaNoga = zaw.LepszaNoga,
                    DoWeryfikacji = zaw.DoWeryfikacji
                });
            }
            return kopia;
        }

        // Wykrywanie kolizji kolorów strojów
        public bool Equals(Druzyna other)
        {
            if (other == null) return false;
            return this.KolorDomowy == other.KolorDomowy;
        }
    }
}