using Algoritmos_de_Planificacion_;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PruebasUnitarias
{
    /// <summary>
    /// Pruebas de caracterización de <see cref="Cola"/>: documentan el comportamiento
    /// actual de la estructura de cola enlazada usada por los simuladores.
    /// Se usan solo los miembros públicos de la biblioteca.
    /// </summary>
    [TestClass]
    public class ColaPruebas
    {
        [TestMethod]
        public void ColaNueva_EstaVacia()
        {
            var cola = new Cola();

            Assert.IsTrue(cola.ColaVacia());
            Assert.IsNull(cola.DevolverFrente());
            Assert.IsNull(cola.DevolverFinal());
        }

        [TestMethod]
        public void Encolar_AsignaLetrasConsecutivasDesdeA()
        {
            var cola = new Cola();

            cola.Encolar(5, 0);
            cola.Encolar(3, 2);
            cola.Encolar(7, 4);

            Assert.AreEqual('A', cola.DevolverFrente().Proceso);
            Assert.AreEqual('C', cola.DevolverFinal().Proceso);
            Assert.AreEqual('A', cola.Desencolar().Proceso);
            Assert.AreEqual('B', cola.Desencolar().Proceso);
            Assert.AreEqual('C', cola.Desencolar().Proceso);
            Assert.IsTrue(cola.ColaVacia());
        }

        [TestMethod]
        public void Encolar_ConservaTiempoCpuYTiempoLlegada()
        {
            var cola = new Cola();

            cola.Encolar(4, 0);
            cola.Encolar(9, 3);

            var primero = cola.Desencolar();
            var segundo = cola.Desencolar();

            Assert.AreEqual('A', primero.Proceso);
            Assert.AreEqual(4, primero.TCpu);
            Assert.AreEqual(0, primero.TLlegada);
            Assert.AreEqual('B', segundo.Proceso);
            Assert.AreEqual(9, segundo.TCpu);
            Assert.AreEqual(3, segundo.TLlegada);
        }

        [TestMethod]
        public void Desencolar_ActualizaFrenteYFinal()
        {
            var cola = new Cola();
            cola.Encolar(2, 0);
            cola.Encolar(6, 1);

            var primero = cola.Desencolar();

            Assert.AreEqual('A', primero.Proceso);
            Assert.AreEqual('B', cola.DevolverFrente().Proceso);
            Assert.AreEqual('B', cola.DevolverFinal().Proceso);
            Assert.IsFalse(cola.ColaVacia());
        }

        [TestMethod]
        public void EncolarNodo_RespetaElNodoRecibido()
        {
            var cola = new Cola();
            var nodo = new Nodo { Proceso = 'Z', TCpu = 8, TLlegada = 5 };

            cola.Encolar(nodo);

            var frente = cola.DevolverFrente();
            Assert.AreEqual('Z', frente.Proceso);
            Assert.AreEqual(8, frente.TCpu);
            Assert.AreEqual(5, frente.TLlegada);
            Assert.AreSame(nodo, frente);
            Assert.AreSame(nodo, cola.DevolverFinal());
        }

        [TestMethod]
        public void ClonarCola_CopiaContenidoSinCompartirNodos()
        {
            var original = new Cola();
            original.Encolar(3, 0);
            original.Encolar(5, 1);

            var clon = original.ClonarCola();

            // Mismo contenido y nodos distintos
            var nodoOriginal = original.Desencolar();
            var nodoClon = clon.Desencolar();
            Assert.AreEqual('A', nodoOriginal.Proceso);
            Assert.AreEqual('A', nodoClon.Proceso);
            Assert.AreEqual(nodoOriginal.TCpu, nodoClon.TCpu);
            Assert.AreEqual(nodoOriginal.TLlegada, nodoClon.TLlegada);
            Assert.AreNotSame(nodoOriginal, nodoClon);

            nodoClon.TCpu = 99;
            // El clon restante (proceso B) y el original (proceso B) son nodos distintos
            // y conservan el TCpu original.
            Assert.AreEqual('B', original.DevolverFrente().Proceso);
            Assert.AreEqual('B', clon.DevolverFrente().Proceso);
            Assert.AreEqual(5, original.DevolverFrente().TCpu);
            Assert.AreEqual(5, clon.DevolverFrente().TCpu);
            Assert.AreNotSame(original.DevolverFrente(), clon.DevolverFrente());
        }

        [TestMethod]
        public void ClonarCola_MantieneElContadorDeLetras()
        {
            var original = new Cola();
            original.Encolar(1, 0);
            original.Encolar(1, 0);

            var clon = original.ClonarCola();
            clon.Encolar(1, 0);

            Assert.AreEqual('C', clon.DevolverFinal().Proceso);
            // El original no se ve afectado por encolar en el clon.
            Assert.AreEqual('B', original.DevolverFinal().Proceso);
        }
    }
}
