using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nikola_Marusic_projekat_programiranje
{
    public abstract class Tim
    {
        private string ime;
        private int brojodigranihutakmica, brojpobeda, brojporaza;
        public string Ime
        {
            get { return ime; }
            set { ime = value; }
        }
        public int Brojodigranihutakmica
        {
            get { return brojodigranihutakmica; }
            set { brojodigranihutakmica = value; }
        }
        public int Brojpobeda
        {
            get { return brojpobeda; }
        set {brojpobeda = value; }
        }
        public int Brojporaza
        {
            get { return brojporaza;}
            set { brojporaza=value;}
        }
        // Konstruktor
        protected Tim(string ime, int brojodigranihutakmica, int brojpobeda, int brojporaza)
        {
            this.ime = ime;
            this.brojodigranihutakmica = brojodigranihutakmica;
            this.brojpobeda=brojpobeda;
            this.brojporaza= brojporaza;
        }

        // Apstraktna metoda za prikaz statistike
        public abstract string PrikaziStatistiku();
    }
}
