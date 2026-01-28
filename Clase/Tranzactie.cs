using Proiect.DataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect
{
    [Serializable]
    public class Tranzactie
    {
        public Guid Id { get; set; }
        public Serviciu Serviciu { get; set; }
        public Turist Turist { get; set; }
        public string statusPlata { get; set; }
        public string tipPlata { get; set; }

        //expresii lambda pentru datagridview
        public string ServiciuNume => Serviciu?.Nume;
        public string TuristNume => Turist?.Nume;
        public string TuristPrenume => Turist?.Prenume;
        public int TuristVarsta => Turist?.Varsta ?? 0;
        public double ServiciuPret => Serviciu?.Pret ?? 0;

       
    }
}
