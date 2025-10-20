using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos_de_Planificacion_
{
    public class Nodo
    {
        Char proceso;
        int tCpu;
        int tLlegada;
        Nodo direccion;

        public Nodo()
        {
            proceso = ' ';
            tCpu = 0;
            tLlegada = 0;
            direccion = null;
        }

        public char Proceso { get => proceso; set => proceso = value; }
        public int TCpu { get => tCpu; set => tCpu = value; }
        public int TLlegada { get => tLlegada; set => tLlegada = value; }
        internal Nodo Direccion{ get => direccion; set => direccion = value; }
    }
}
