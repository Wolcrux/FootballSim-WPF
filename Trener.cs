using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Football_sim
{
    public class Trener : CzlonekKlubu
    {
        private int _doswiadczenie;

        public int DoswiadczenieTrenerskieLat
        {
            get => _doswiadczenie;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(DoswiadczenieTrenerskieLat), "Doświadczenie nie może być ujemne.");
                _doswiadczenie = value;
            }
        }

        public string PreferowanyStylGry { get; set; }

        public override string PobierzSzczegoly()
        {
            return $"[TRENER] {base.PobierzSzczegoly()} | Dośw: {DoswiadczenieTrenerskieLat} lat | Styl: {PreferowanyStylGry}";
        }
    }
}