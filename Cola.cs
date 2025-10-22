using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos_de_Planificacion_
{
    public class Cola
    {
        Nodo frente, final, nuevo;
        int contador;
        public Cola()
        {
            frente = null;
            final = null;
            nuevo = null;
            contador = -1;
        }
        public void CrearNodo(int tCpu, int tLlegada)
        {
            string letras = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            contador++;

            nuevo = new Nodo();
            nuevo.Proceso = letras[contador];
            nuevo.TCpu = tCpu;
            nuevo.TLlegada = tLlegada;
            nuevo.Direccion = null;
        }
        public void Encolar(int tCpu, int tLlegada)
        {
            CrearNodo(tCpu, tLlegada);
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
        public Nodo Desencolar()
        {
            Nodo puntAux = frente;
            frente = frente.Direccion;
            puntAux.Direccion = null;
            return puntAux;
        }
        public Nodo DevolverFrente()
        {
            return frente;
        }
        public Nodo DevolverFinal()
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
