using System;
using System.Linq;
using System.Text.Json.Serialization;

namespace Football_sim
{
    public class Zawodnik : CzlonekKlubu, IComparable<Zawodnik>, IReagujacyNaForme
    {
        private static readonly string[] DozwolonePozycje = { "Bramkarz", "Obrońca", "Pomocnik", "Napastnik" };
        private int _ovr;
        private string _pozycja;

        public int OVR
        {
            get => _ovr;
            set
            {
                if (value < 1 || value > 99)
                    throw new ArgumentOutOfRangeException(nameof(OVR), "OVR musi mieścić się w zakresie 1–99.");
                _ovr = value;
            }
        }

        public int BazowyOVR { get; set; }

        public string Pozycja
        {
            get => _pozycja;
            set
            {
                if (!DozwolonePozycje.Contains(value))
                    throw new ArgumentException($"Nieprawidłowa pozycja: {value}.");
                _pozycja = value;
            }
        }

        public string LepszaNoga { get; set; }
        public bool DoWeryfikacji { get; set; }

        [JsonIgnore]
        public string SkrotPozycji => Pozycja.Length >= 3 ? Pozycja.Substring(0, 3).ToUpper() : Pozycja;

        [JsonIgnore]
        public string PelnaNazwa => string.IsNullOrWhiteSpace(Imie) ? Nazwisko : $"{Imie} {Nazwisko}";

        // Paleta o wysokim kontraście, bezpieczna dla osób z daltonizmem
        [JsonIgnore]
        public string KolorPozycjiHex => Pozycja switch
        {
            "Napastnik" => "#1D4ED8", // Mocny niebieski
            "Pomocnik" => "#0F766E",  // Ciemny morski/turkus
            "Obrońca" => "#B45309",   // Ciemny bursztyn/złoto
            "Bramkarz" => "#1E293B",  // Ciemny grafit (nie zlewa się z niebieskim)
            _ => "#64748B"
        };

        public override string PobierzSzczegoly()
        {
            string noga = string.IsNullOrWhiteSpace(LepszaNoga) ? "Brak danych" : LepszaNoga;
            return $"[ZAW] {base.PobierzSzczegoly()} | Poz: {Pozycja} | OVR: {OVR} | Noga: {noga}";
        }

        public override string ToString()
        {
            return $"{SkrotPozycji} | {PelnaNazwa} | OVR: {OVR}";
        }

        public void ZaktualizujForme(int wartoscFormy)
        {
            double maxSkok = (100.0 - BazowyOVR) / 4.0;
            double modyfikator = wartoscFormy / 10.0;
            int zmiana = (int)Math.Round(maxSkok * modyfikator);
            OVR = Math.Clamp(BazowyOVR + zmiana, 1, 99);
        }

        public int CompareTo(Zawodnik other)
        {
            if (other == null) return 1;
            int mojaWaga = PrzypiszWagePozycji(this.Pozycja);
            int innaWaga = PrzypiszWagePozycji(other.Pozycja);
            if (mojaWaga != innaWaga) return mojaWaga.CompareTo(innaWaga);
            int porownanieOvr = other.OVR.CompareTo(this.OVR);
            if (porownanieOvr != 0) return porownanieOvr;
            return string.Compare(this.Nazwisko, other.Nazwisko, StringComparison.Ordinal);
        }

        private int PrzypiszWagePozycji(string poz)
        {
            if (poz == "Bramkarz") return 4;
            if (poz == "Obrońca") return 3;
            if (poz == "Pomocnik") return 2;
            if (poz == "Napastnik") return 1;
            return 0;
        }
    }
}