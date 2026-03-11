using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EsClassDiagram
{
    public class Donazione
    {
        public Donatore Donatore { get; set; }
        public double Importo { get; set; }
        public DateTime Data { get; set; }

        public Progetto Progetto { get; set; }

        
    }
}