using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Nikola_Marusic_projekat_programiranje
{
    public class Timovi:Tim,IComparable<Timovi>
    {

        public Timovi(int Redni_broj,string ime, int brojodigranihutakmica, int brojpobeda, int brojporaza)
              : base(ime, brojodigranihutakmica, brojpobeda, brojporaza)
        {
            this.Redni_broj= Redni_broj;
        }

        public int Redni_broj { get; set; }

        // Implementacija interfejsa IComparable<Timovi>
        public int CompareTo(Timovi other)
        {
            // Sortiranje po broju pobeda u opadajućem redosledu
            return other.Brojpobeda.CompareTo(Brojpobeda);
        }

        // Implementacija apstraktne metode
        public override string PrikaziStatistiku()
        {
            // Koristi formatiranje niza da postaviš širinu svake kolone
            return string.Format("{0,-10} {1,-5} {2,-5} {3,-5}", Ime, Brojodigranihutakmica, Brojpobeda, Brojporaza);
        }



    }
}
