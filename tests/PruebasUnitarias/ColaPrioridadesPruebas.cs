using Algoritmos_de_Planificacion_;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PruebasUnitarias
{
    /// <summary>
    /// Pruebas de caracterización de <see cref="ColaPrioridades"/>: documentan el
    /// comportamiento actual de la estructura usada por el algoritmo de prioridades.
    /// Se usan solo los miembros públicos de la biblioteca.
    /// </summary>
    [TestClass]
    public class ColaPrioridadesPruebas
    {
        [TestMethod]
        public void ColaNueva_EstaVacia()
        {
            var cola = new ColaPrioridades();

            Assert.IsTrue(cola.ColaVacia());
            Assert.IsNull(cola.DevolverFrente());
            Assert.IsNull(cola.DevolverFinal());
        }

        [TestMethod]
        public void Encolar_AsignaLetrasConsecutivasYGuardaPrioridad()
        {
            var cola = new ColaPrioridades();

            cola.Encolar(2, 5, 0);
            cola.Encolar(1, 4, 3);

            var primero = cola.Desencolar();
            var segundo = cola.Desencolar();

            Assert.AreEqual('A', primero.Proceso);
            Assert.AreEqual(2, primero.Prioridad);
            Assert.AreEqual(5, primero.TCpu);
            Assert.AreEqual(0, primero.TLlegada);

            Assert.AreEqual('B', segundo.Proceso);
            Assert.AreEqual(1, segundo.Prioridad);
            Assert.AreEqual(4, segundo.TCpu);
            Assert.AreEqual(3, segundo.TLlegada);
        }

        [TestMethod]
        public void Desencolar_DevuelveNullSiEstaVacia()
        {
            var cola = new ColaPrioridades();

            Assert.IsNull(cola.Desencolar());
        }

        [TestMethod]
        public void Desencolar_ActualizaFrenteYFinal()
        {
            var cola = new ColaPrioridades();
            cola.Encolar(3, 2, 0);
            cola.Encolar(1, 6, 1);

            var primero = cola.Desencolar();

            Assert.AreEqual('A', primero.Proceso);
            Assert.AreEqual('B', cola.DevolverFrente().Proceso);
            Assert.AreEqual('B', cola.DevolverFinal().Proceso);

            var segundo = cola.Desencolar();
            Assert.AreEqual('B', segundo.Proceso);
            Assert.IsTrue(cola.ColaVacia());
            Assert.IsNull(cola.DevolverFrente());
            Assert.IsNull(cola.DevolverFinal());
        }

        [TestMethod]
        public void EncolarNodoExistente_LimpiaElEnlaceSiguiente()
        {
            var cola = new ColaPrioridades();
            var nodo = new NodoPrioridades { Proceso = 'X', Prioridad = 2, TCpu = 7, TLlegada = 4 };

            cola.Encolar(nodo);

            Assert.AreEqual('X', cola.DevolverFrente().Proceso);
            Assert.AreSame(nodo, cola.DevolverFrente());
            Assert.AreSame(nodo, cola.DevolverFinal());
        }

        [TestMethod]
        public void ClonarCola_CopiaContenidoSinCompartirNodos()
        {
            var original = new ColaPrioridades();
            original.Encolar(2, 3, 0);
            original.Encolar(1, 5, 1);

            var clon = original.ClonarCola();

            var nodoOriginal = original.Desencolar();
            var nodoClon = clon.Desencolar();
            Assert.AreEqual('A', nodoOriginal.Proceso);
            Assert.AreEqual('A', nodoClon.Proceso);
            Assert.AreEqual(nodoOriginal.Prioridad, nodoClon.Prioridad);
            Assert.AreEqual(nodoOriginal.TCpu, nodoClon.TCpu);
            Assert.AreEqual(nodoOriginal.TLlegada, nodoClon.TLlegada);
            Assert.AreNotSame(nodoOriginal, nodoClon);

            nodoClon.TCpu = 99;
            Assert.AreEqual('B', original.DevolverFrente().Proceso);
            Assert.AreEqual('B', clon.DevolverFrente().Proceso);
            Assert.AreEqual(5, original.DevolverFrente().TCpu);
            Assert.AreEqual(5, clon.DevolverFrente().TCpu);
            Assert.AreNotSame(original.DevolverFrente(), clon.DevolverFrente());
        }

        [TestMethod]
        public void ClonarCola_MantieneElContadorDeLetras()
        {
            var original = new ColaPrioridades();
            original.Encolar(1, 1, 0);
            original.Encolar(1, 1, 0);

            var clon = original.ClonarCola();
            clon.Encolar(1, 1, 0);

            Assert.AreEqual('C', clon.DevolverFinal().Proceso);
            Assert.AreEqual('B', original.DevolverFinal().Proceso);
        }
    }
}
