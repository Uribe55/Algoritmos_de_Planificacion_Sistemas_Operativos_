using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos_de_Planificacion_
{
    public class NodoPrioridades
    {
        Char proceso;
        int prioridad;
        int tCpu;
        int tLlegada;
        NodoPrioridades direccion;

        public NodoPrioridades()
        {
            proceso = ' ';
            prioridad = 0;
            tCpu = 0;
            tLlegada = 0;
            direccion = null;
        }

        public char Proceso { get => proceso; set => proceso = value; }
        public int Prioridad { get => prioridad; set => prioridad = value; }
        public int TCpu { get => tCpu; set => tCpu = value; }
        public int TLlegada { get => tLlegada; set => tLlegada = value; }
        internal NodoPrioridades Direccion { get => direccion; set => direccion = value; }
    }
}
