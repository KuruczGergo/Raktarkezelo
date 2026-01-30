using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace raktarkezelo
{
    public class Raktar
    {
        private List<Termek> keszlet;

        public Raktar()
        {
            keszlet = new List<Termek>();
        }

        public void Hozzaad(Termek t)
        {
            if (t is Elelmiszer)
                if (((Elelmiszer)t).LejartE())
                    keszlet.Add(t);
        }
        public void Listaz()
        {
            foreach (Termek t in keszlet)
            {
                t.Info();
            }
        }

        public void ElelmiszerekListazasa()
        {
            foreach (Termek t in keszlet)
            {
                if (t is Elelmiszer)
                {
                    t.Info();
                }
            }
        }
    }
}
