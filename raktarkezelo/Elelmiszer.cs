using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace raktarkezelo
{
    public class Elelmiszer : Termek
    {
        private int lejaratiSzam;
        public Elelmiszer(string nev, int ar, int lejaratiSzam) : base(nev, ar)
        {
            this.lejaratiSzam = lejaratiSzam;
        }

        public bool LejartE()
        {
            if (lejaratiSzam < 10)
            {
                Console.WriteLine("A termék lejárt");
                return false;
            }
            return true;

        }
    }


}
