using System;
using System.Collections.Generic;
using System.Linq;

namespace Football_sim
{
    public class RaportMinuty
    {
        // Zmiana na listy, aby móc obsługiwać wielolinijkowe logi (np. gol + asysta w nowej linii)
        public List<string> KomunikatyGosp { get; set; } = new List<string>();
        public List<string> KomunikatyGosc { get; set; } = new List<string>();
        public bool GolGosp { get; set; }
        public bool GolGosc { get; set; }
    }

    public class SilnikMeczowy
    {
        private Druzyna _gosp;
        private Druzyna _gosc;
        private Random _random = new Random();
        private Dictionary<int, Druzyna> _harmonogram;

        public SilnikMeczowy(Druzyna gosp, Druzyna gosc)
        {
            if (gosp == null || gosc == null)
                throw new NiedozwolonyMeczException("Obie drużyny muszą być wybrane.");

            if (gosp.Nazwa == gosc.Nazwa)
                throw new NiedozwolonyMeczException("Drużyna nie może zagrać meczu sama ze sobą!");

            if (gosp.Zawodnicy.Count < 11 || gosc.Zawodnicy.Count < 11)
                throw new NiedozwolonyMeczException("Każda drużyna musi mieć minimum 11 zawodników.");

            _gosp = gosp;
            _gosc = gosc;
            _harmonogram = GenerujHarmonogram();
        }
        
        public RaportMinuty SymulujMinute(int minuta)
        {
            var raport = new RaportMinuty();

            if (!_harmonogram.ContainsKey(minuta))
                return raport;

            Druzyna atakujaca = _harmonogram[minuta];
            Druzyna broniaca = (atakujaca == _gosp) ? _gosc : _gosp;
            bool gospAtakuje = (atakujaca == _gosp);

            // Faza 1: Losowanie kreatora akcji
            bool czyPrzeszlo = RozegrajFaze1(atakujaca, broniaca, out double silaPom, out double silaObr, out string nazwKreatora, out string nazwObr);

            if (czyPrzeszlo)
            {
                double xG = RozegrajFaze2(atakujaca, broniaca, silaPom, silaObr);

                // Faza 3: Losowanie strzelca i ocena strzału
                bool czyGol = RozegrajFaze3(atakujaca, broniaca, xG, out string nazwStrzelca, out string nazwBramkarza, out string rezultatAkcji);

                string wiadomosc = czyGol
                    ? $"{minuta}' GOL! {nazwStrzelca} - {rezultatAkcji}"
                    : $"{minuta}' {nazwStrzelca} uderza: {rezultatAkcji}";

                List<string> noweLogi = new List<string> { wiadomosc };

                // LOGIKA ASYSTY
                if (czyGol)
                {
                    if (nazwStrzelca == nazwKreatora) noweLogi.Add("   -> Akcja indywidualna");
                    else noweLogi.Add($"   -> Asysta: {nazwKreatora}");
                }

                // Dodanie logów do odpowiedniej drużyny
                if (gospAtakuje)
                {
                    raport.KomunikatyGosp.AddRange(noweLogi);
                    if (czyGol) raport.GolGosp = true;
                }
                else
                {
                    raport.KomunikatyGosc.AddRange(noweLogi);
                    if (czyGol) raport.GolGosc = true;
                }
            }
            else
            {
                // Strata
                string wiadomosc = $"{minuta}' Udany odbiór: {nazwObr} zatrzymuje atak ({nazwKreatora})";
                if (gospAtakuje) raport.KomunikatyGosc.Add(wiadomosc);
                else raport.KomunikatyGosp.Add(wiadomosc);
            }

            return raport;
        }

        private Dictionary<int, Druzyna> GenerujHarmonogram()
        {
            var harmonogram = new Dictionary<int, Druzyna>();
            int akcjeGosp = LiczbaAkcji(_gosp, _gosc);
            int akcjeGosc = LiczbaAkcji(_gosc, _gosp);

            LosujMinuty(harmonogram, _gosp, akcjeGosp);
            LosujMinuty(harmonogram, _gosc, akcjeGosc);
            return harmonogram.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
        }

        private int LiczbaAkcji(Druzyna atak, Druzyna obrona)
        {
            double bazaProb = 10.0 + (atak.aOVR - obrona.aOVR) / 3.0;
            double modStylu = (atak.StylGry - 50.0) / 20.0;
            double los = (_random.NextDouble() * 4.0) - 2.0;
            return Math.Clamp((int)Math.Round(bazaProb + modStylu + los), 4, 16);
        }

        private void LosujMinuty(Dictionary<int, Druzyna> harmonogram, Druzyna druzyna, int liczbaProb)
        {
            for (int i = 0; i < liczbaProb; i++)
            {
                int minuta; bool wolna; int probyLosowania = 0;
                do
                {
                    minuta = _random.Next(1, 91);
                    probyLosowania++;
                    wolna = probyLosowania > 100 ? !harmonogram.ContainsKey(minuta) : !harmonogram.ContainsKey(minuta) && !harmonogram.ContainsKey(minuta + 1);
                } while (!wolna);
                harmonogram[minuta] = druzyna;
            }
        }

        private bool RozegrajFaze1(Druzyna atak, Druzyna obrona, out double silaPom, out double silaObr, out string nazwKreatora, out string nazwObr)
        {
            var pomocnicy = atak.Zawodnicy.Where(z => z.Pozycja == "Pomocnik").ToList();
            var napastnicy = atak.Zawodnicy.Where(z => z.Pozycja == "Napastnik").ToList();
            var obroncy = obrona.Zawodnicy.Where(z => z.Pozycja == "Obrońca").ToList();

            // 60% szans na pomocnika, 40% na napastnika (z zabezpieczeniem w przypadku braku pomocników)
            List<Zawodnik> potencjalniKreatorzy = (_random.NextDouble() < 0.60 && pomocnicy.Any()) ? pomocnicy : (napastnicy.Any() ? napastnicy : atak.Zawodnicy);

            var kreator = potencjalniKreatorzy[_random.Next(potencjalniKreatorzy.Count)];
            var obronca = obroncy[_random.Next(obroncy.Count)];

            nazwKreatora = kreator.Nazwisko;
            nazwObr = obronca.Nazwisko;

            double lepszyOVR = Math.Max(atak.aOVR, obrona.aOVR);
            double mnoznikAtaku = 1.0 + (atak.StylGry - 50.0) / 250.0;
            double mnoznikObrony = 1.0 + (50.0 - obrona.StylGry) / 250.0;

            double losPom = (_random.NextDouble() * ((100.0 - lepszyOVR) * 2.3) / 100.0) + (0.01 * lepszyOVR);
            double losObr = (_random.NextDouble() * ((100.0 - lepszyOVR) * 2.3) / 100.0) + (0.01 * lepszyOVR);

            // Używamy OVR wybranego gracza, ale zawsze aPOM formacji jako wsparcia drużyny
            silaPom = Math.Sqrt(kreator.OVR * atak.aPOM) * Math.Sqrt(mnoznikAtaku) * losPom;
            silaObr = Math.Sqrt(obronca.OVR * obrona.aOBR) * Math.Sqrt(mnoznikObrony) * losObr;

            return (silaPom - silaObr) >= 6.5; // Naprawiono ucięty znak "-"
        }

        private double RozegrajFaze2(Druzyna atak, Druzyna obrona, double silaPom, double silaObr)
        {
            double xG = ((silaPom - silaObr) / 80.0) + ((atak.aATK - obrona.aOBR) / 200.0); // Naprawiono ucięty znak "-"
            return Math.Clamp(xG, 0.05, 0.50);
        }

        private bool RozegrajFaze3(Druzyna atak, Druzyna obrona, double xG, out string nazwStrzelca, out string nazwBramkarza, out string rezultatAkcji)
        {
            var napastnicy = atak.Zawodnicy.Where(z => z.Pozycja == "Napastnik").ToList();
            var pomocnicy = atak.Zawodnicy.Where(z => z.Pozycja == "Pomocnik").ToList();
            var bramkarze = obrona.Zawodnicy.Where(z => z.Pozycja == "Bramkarz").ToList();

            // 60% szans na napastnika, 40% na pomocnika do finalizacji
            List<Zawodnik> potencjalniStrzelcy = (_random.NextDouble() < 0.60 && napastnicy.Any()) ? napastnicy : (pomocnicy.Any() ? pomocnicy : atak.Zawodnicy);

            var strzelec = potencjalniStrzelcy[_random.Next(potencjalniStrzelcy.Count)];
            var bramkarz = bramkarze[0];

            nazwStrzelca = strzelec.Nazwisko;
            nazwBramkarza = bramkarz.Nazwisko;

            double rozrzutStrzelca = (100.0 - strzelec.OVR) / 100.0;
            double rozrzutBramkarza = (100.0 - bramkarz.OVR) / 100.0;

            double losStrzelca = 1.0 + (_random.NextDouble() * rozrzutStrzelca) - (rozrzutStrzelca / 2.0);
            double losBramkarza = 1.0 + (_random.NextDouble() * rozrzutBramkarza) - (rozrzutBramkarza / 2.0);

            // Zawsze korzysta ze średniej formy ataku aATK dla siły całego zespołu
            double silaStrzelca = Math.Sqrt(strzelec.OVR * atak.aATK) * losStrzelca;
            double silaBramkarza = Math.Sqrt(bramkarz.OVR * obrona.aOBR) * losBramkarza;

            double sredniOvrMeczu = (atak.aOVR + obrona.aOVR) / 2.0;
            double modStrzalu = Math.Clamp(1.0 + (((silaStrzelca - silaBramkarza) / sredniOvrMeczu) * 2.0), 0.2, 1.8); // Naprawiono "-"

            double szansaNaGola = Math.Clamp((xG * 100.0) * modStrzalu, 1.0, 95.0); // Naprawiono mnożenie
            double los = _random.NextDouble() * 100.0;

            if (los <= szansaNaGola)
            {
                double k = (szansaNaGola - los) / szansaNaGola; // Naprawiono ucięty znak odejmowania

                if (k > 0.8) rezultatAkcji = "Gol stadiony świata! Co za bomba!";
                else if (k > 0.6) rezultatAkcji = "Niesamowity strzał finezyjny!";
                else if (k > 0.4) rezultatAkcji = "Pewne wykończenie.";
                else if (k > 0.2) rezultatAkcji = "Piłka po palcach wpada do siatki!";
                else rezultatAkcji = "Ależ błąd bramkarza!";

                return true;
            }
            else
            {
                double k = (los - szansaNaGola) / (100.0 - szansaNaGola); // Naprawiono ucięty znak odejmowania

                if (k > 0.8) rezultatAkcji = "Piłka ląduje w trybunach! Fatalnie.";
                else if (k > 0.5) rezultatAkcji = "Mocno skiksował, strzał niecelny.";
                else if (k > 0.3) rezultatAkcji = "Bramkarz bez problemu łapie piłkę.";
                else if (k > 0.15) rezultatAkcji = "Fenomenalna parada bramkarza!";
                else if (k > 0.05) rezultatAkcji = "Słupek ratuje zespół!";
                else rezultatAkcji = "Poprzeczka! Centymetry od gola!";

                return false;
            }
        }
    }
}