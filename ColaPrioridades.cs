using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos_de_Planificacion_
{
    public class ColaPrioridades
    {
        NodoPrioridades frente, final, nuevo;
        int contador;
        public ColaPrioridades()
        {
            frente = null;
            final = null;
            nuevo = null;
            contador = -1;
        }
        public void CrearNodo(int prioridad, int tCpu, int tLlegada)
        {
            string letras = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            contador++;

            nuevo = new NodoPrioridades();
            nuevo.Proceso = letras[contador];
            nuevo.Prioridad = prioridad;
            nuevo.TCpu = tCpu;
            nuevo.TLlegada = tLlegada;
            nuevo.Direccion = null;
        }
        public void Encolar(int prioridad, int tCpu, int tLlegada)
        {
            CrearNodo(prioridad, tCpu, tLlegada);
            if (frente == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                final.Direccion = nuevo;
                final = nuevo;
            }
        }
        public NodoPrioridades Desencolar()
        {
            NodoPrioridades puntAux = frente;
            frente = frente.Direccion;
            puntAux.Direccion = null;
            return puntAux;
        }
        public NodoPrioridades DevolverFrente()
        {
            return frente;
        }
        public NodoPrioridades DevolverFinal()
        {
            return final;
        }
        public bool ColaVacia()
        {
            if (frente == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
