using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace raktarkezelo
{
    public class Termek
    {
        protected string nev;
        protected int ar;

        public Termek(string nev, int ar)
        {
            this.nev = nev;
            this.ar = ar;
        }

        public void Info()
        {
            Console.WriteLine($"A termék neve: {nev}, ára: {ar}Ft");
        }
    }
}
