using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace Football_sim
    {
        public class NiedozwolonyMeczException : Exception
        {
            public NiedozwolonyMeczException() : base("Nie można rozegrać takiego meczu.") { }
            public NiedozwolonyMeczException(string message) : base(message) { }
        }
    }
