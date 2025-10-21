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
        // 🔹 NUEVO MÉTODO: Encola un nodo ya existente (usado para mover procesos a colaListos)
        public void Encolar(NodoPrioridades nodoExistente)
        {
            // NO se llama a CrearNodo, NO se incrementa el contador, 
            // y se mantiene el Proceso ('A', 'B', etc.) original.
            nodoExistente.Direccion = null; // Asegurar que no arrastre la referencia de la cola anterior

            if (frente == null)
            {
                frente = nodoExistente;
                final = nodoExistente;
            }
            else
            {
                final.Direccion = nodoExistente;
                final = nodoExistente;
            }
        }
        public NodoPrioridades Desencolar()
        {
            if (frente == null) return null;

            NodoPrioridades nodoDesencolado = frente;
            frente = frente.Direccion;

            if (frente == null)
                final = null;

            nodoDesencolado.Direccion = null;
            return nodoDesencolado;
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
        public ColaPrioridades ClonarCola()
        {
            ColaPrioridades nuevaCola = new ColaPrioridades();
            // Clonamos el contador para mantener el índice de la letra del proceso correcto.
            nuevaCola.contador = this.contador;
            NodoPrioridades actual = this.frente;
            while (actual != null)
            {
                NodoPrioridades nodoClon = new NodoPrioridades();
                nodoClon.Proceso = actual.Proceso; // Clonar la letra del proceso
                nodoClon.Prioridad = actual.Prioridad;
                nodoClon.TCpu = actual.TCpu;
                nodoClon.TLlegada = actual.TLlegada;
                nodoClon.Direccion = null;

                // Añadir el nodo clonado al final de la nueva cola
                if (nuevaCola.frente == null)
                {
                    nuevaCola.frente = nodoClon;
                    nuevaCola.final = nodoClon;
                }
                else
                {
                    nuevaCola.final.Direccion = nodoClon;
                    nuevaCola.final = nodoClon;
                }

                actual = actual.Direccion;
            }
            return nuevaCola;
        }
    }
}
