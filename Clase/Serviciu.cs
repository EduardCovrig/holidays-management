using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect
{
    [Serializable]
    public class Serviciu 
    {
       public Guid Id { get; set; }
       public string Nume { get; set; }
       public double Pret { get; set; }
    }
}
