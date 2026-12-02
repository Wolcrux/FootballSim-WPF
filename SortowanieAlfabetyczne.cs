using System.Collections.Generic;

namespace Football_sim
{
    public class SortowanieAlfabetyczne : IComparer<Zawodnik>
    {
        public int Compare(Zawodnik x, Zawodnik y)
        {
            if (x == null || y == null) return 0;
            return string.Compare(x.Nazwisko, y.Nazwisko, System.StringComparison.Ordinal);
        }
    }
}