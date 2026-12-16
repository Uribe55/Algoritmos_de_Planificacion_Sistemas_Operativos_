using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Algoritmos_de_Planificacion_;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PruebasUnitarias
{
    /// <summary>
    /// Pruebas funcionales de los cinco simuladores de planificación de CPU.
    /// Invocan el manejador Load de cada formulario de resolución en un hilo STA
    /// y leen la línea de tiempo y la tabla de resultados que muestra la aplicación.
    /// </summary>
    [TestClass]
    public class SimuladorPruebas
    {
        private class Simulacion
        {
            public List<Tuple<int, string>> LineaTiempo = new List<Tuple<int, string>>();
            public List<Tuple<char, int, int>> Resultados = new List<Tuple<char, int, int>>();
        }

        private static void EnSTA(Action accion)
        {
            Exception error = null;
            var hilo = new Thread(() =>
            {
                try { accion(); }
                catch (Exception ex) { error = ex; }
            });
            hilo.SetApartmentState(ApartmentState.STA);
            hilo.Start();
            if (!hilo.Join(TimeSpan.FromSeconds(30)))
                throw new TimeoutException("La simulación superó el tiempo límite");
            if (error != null)
                throw new AssertFailedException(error.ToString());
        }

        private static Cola CrearCola(params int[][] procesos)
        {
            var cola = new Cola();
            foreach (var p in procesos)
                cola.Encolar(p[0], p[1]);
            return cola;
        }

        private static ColaPrioridades CrearColaPrioridades(params int[][] procesos)
        {
            var cola = new ColaPrioridades();
            foreach (var p in procesos)
                cola.Encolar(p[0], p[1], p[2]);
            return cola;
        }

        private static Simulacion Leer(Form form)
        {
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var dtgResolucion = (DataGridView)form.GetType().GetField("Dtg_Resolucion", flags).GetValue(form);
            var dtgResultados = (DataGridView)form.GetType().GetField("Dtg_Resultados", flags).GetValue(form);
            var sim = new Simulacion();

            foreach (DataGridViewRow row in dtgResolucion.Rows)
            {
                if (row.IsNewRow || row.Cells[0].Value == null) continue;
                int tiempo = int.Parse(row.Cells[0].Value.ToString());
                string ejecucion = row.Cells[1].Value == null ? "" : row.Cells[1].Value.ToString();
                sim.LineaTiempo.Add(Tuple.Create(tiempo, ejecucion));
            }

            foreach (DataGridViewRow row in dtgResultados.Rows)
            {
                if (row.IsNewRow || row.Cells[0].Value == null) continue;
                string proceso = row.Cells[0].Value.ToString();
                if (proceso == "Promedio") continue;
                sim.Resultados.Add(Tuple.Create(
                    proceso[0],
                    int.Parse(row.Cells[1].Value.ToString()),
                    int.Parse(row.Cells[2].Value.ToString())));
            }

            return sim;
        }

        private static void InvocarLoad(Form form, string nombreMetodo)
        {
            var metodo = form.GetType().GetMethod(nombreMetodo, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(metodo, "No se encontró el manejador " + nombreMetodo);
            metodo.Invoke(form, new object[] { form, EventArgs.Empty });
        }

        private static Simulacion SimularFCFS(params int[][] procesos)
        {
            Simulacion sim = null;
            EnSTA(() =>
            {
                var form = new Fmr_Resolucion_FCFS(CrearCola(procesos));
                InvocarLoad(form, "Fmr_Resolucion_FCFS_Load_1");
                sim = Leer(form);
            });
            return sim;
        }

        private static Simulacion SimularSJF(params int[][] procesos)
        {
            Simulacion sim = null;
            EnSTA(() =>
            {
                var form = new Fmr_ResolucionSJF(CrearCola(procesos));
                InvocarLoad(form, "Fmr_ResolucionSJF_Load");
                sim = Leer(form);
            });
            return sim;
        }

        private static Simulacion SimularSRT(params int[][] procesos)
        {
            Simulacion sim = null;
            EnSTA(() =>
            {
                var form = new Fmr_Resolucion_SRT(CrearCola(procesos));
                InvocarLoad(form, "Fmr_Resolucion_SRT_Load");
                sim = Leer(form);
            });
            return sim;
        }

        private static Simulacion SimularRR(int quantum, int ctx, params int[][] procesos)
        {
            Simulacion sim = null;
            EnSTA(() =>
            {
                var form = new Fmr_Resolucion_Round_Robin(CrearCola(procesos), quantum, ctx);
                InvocarLoad(form, "Fmr_Resolucion_Round_Robin_Load");
                sim = Leer(form);
            });
            return sim;
        }

        private static Simulacion SimularPrioridades(params int[][] procesos)
        {
            Simulacion sim = null;
            EnSTA(() =>
            {
                var form = new Fmr_ResolucionPrioridades(CrearColaPrioridades(procesos));
                InvocarLoad(form, "Fmr_ResolucionPrioridades_Load");
                sim = Leer(form);
            });
            return sim;
        }

        private static string OrdenEjecucion(Simulacion sim)
        {
            var letras = new List<char>();
            foreach (var fila in sim.LineaTiempo)
            {
                string ejec = fila.Item2;
                if (ejec.Length > 0 && ejec[0] >= 'A' && ejec[0] <= 'Z')
                    letras.Add(ejec[0]);
            }
            return new string(letras.ToArray());
        }

        private static void VerificarResultado(Simulacion sim, char proceso, int espera, int retorno)
        {
            var r = sim.Resultados.FirstOrDefault(x => x.Item1 == proceso);
            Assert.IsNotNull(r, "No se encontró el resultado del proceso " + proceso);
            Assert.AreEqual(espera, r.Item2, "Tiempo de espera de " + proceso);
            Assert.AreEqual(retorno, r.Item3, "Tiempo de retorno de " + proceso);
        }

        private static void VerificarTiempoEjecucion(Simulacion sim, int tiempo, char proceso)
        {
            var fila = sim.LineaTiempo.FirstOrDefault(x => x.Item1 == tiempo);
            Assert.IsNotNull(fila, "No se encontró la fila de tiempo " + tiempo);
            Assert.IsTrue(fila.Item2.StartsWith(proceso.ToString()),
                "En t=" + tiempo + " se esperaba " + proceso + " y se mostró '" + fila.Item2 + "'");
        }

        private static void VerificarTiempoOcioso(Simulacion sim, int tiempo)
        {
            var fila = sim.LineaTiempo.FirstOrDefault(x => x.Item1 == tiempo);
            Assert.IsNotNull(fila, "No se encontró la fila de tiempo " + tiempo);
            bool esProceso = fila.Item2.Length > 0 && fila.Item2[0] >= 'A' && fila.Item2[0] <= 'Z';
            Assert.IsFalse(esProceso,
                "En t=" + tiempo + " se esperaba tiempo ocioso y se mostró '" + fila.Item2 + "'");
        }

        [TestMethod]
        public void FCFS_ConLlegadasEscalonadas_OrdenaYCalculaTiempos()
        {
            var sim = SimularFCFS(
                new[] { 5, 0 },
                new[] { 3, 1 },
                new[] { 1, 2 });

            Assert.AreEqual("AAAAABBBC", OrdenEjecucion(sim));
            VerificarResultado(sim, 'A', 0, 5);
            VerificarResultado(sim, 'B', 4, 7);
            VerificarResultado(sim, 'C', 6, 7);
            Assert.AreEqual(3, sim.Resultados.Count);
        }

        [TestMethod]
        public void FCFS_ConTiempoMuerto_IniciaProcesoTardioEnSuLlegada()
        {
            var sim = SimularFCFS(
                new[] { 2, 0 },
                new[] { 3, 4 });

            Assert.AreEqual("AABBB", OrdenEjecucion(sim));
            VerificarTiempoEjecucion(sim, 1, 'A');
            VerificarTiempoEjecucion(sim, 2, 'A');
            VerificarTiempoEjecucion(sim, 5, 'B');
            VerificarTiempoEjecucion(sim, 7, 'B');
            VerificarResultado(sim, 'A', 0, 2);
            VerificarResultado(sim, 'B', 0, 3);
        }

        [TestMethod]
        public void SJF_NoApropiativo_AtiendeElMasCortoAlLiberarseLaCpu()
        {
            var sim = SimularSJF(
                new[] { 7, 0 },
                new[] { 3, 2 },
                new[] { 1, 4 });

            Assert.AreEqual("AAAAAAACBBB", OrdenEjecucion(sim));
            VerificarResultado(sim, 'A', 0, 7);
            VerificarResultado(sim, 'C', 3, 4);
            VerificarResultado(sim, 'B', 6, 9);
        }

        [TestMethod]
        public void SJF_SinTiempoLlegada_AtiendePorRafagaAscendente()
        {
            var sim = SimularSJF(
                new[] { 6, 0 },
                new[] { 2, 0 },
                new[] { 8, 0 });

            Assert.AreEqual("BBAAAAAACCCCCCCC", OrdenEjecucion(sim));
            VerificarResultado(sim, 'B', 0, 2);
            VerificarResultado(sim, 'A', 2, 8);
            VerificarResultado(sim, 'C', 8, 16);
        }

        [TestMethod]
        public void SRT_Apropiativo_DesalojaCuandoLlegaUnoMasCorto()
        {
            var sim = SimularSRT(
                new[] { 7, 0 },
                new[] { 4, 2 });

            Assert.AreEqual("AABBBBAAAAA", OrdenEjecucion(sim));
            VerificarResultado(sim, 'B', 0, 4);
            VerificarResultado(sim, 'A', 4, 11);
        }

        [TestMethod]
        public void SRT_MultiplesDesalojos_OrdenYtiemposEstandar()
        {
            var sim = SimularSRT(
                new[] { 6, 0 },
                new[] { 4, 1 },
                new[] { 2, 2 });

            Assert.AreEqual("ABCCBBBAAAAA", OrdenEjecucion(sim));
            VerificarResultado(sim, 'C', 0, 2);
            VerificarResultado(sim, 'B', 2, 6);
            VerificarResultado(sim, 'A', 6, 12);
        }

        [TestMethod]
        public void RoundRobin_QuantumDos_ConLlegadaIntermedia()
        {
            var sim = SimularRR(2, 0,
                new[] { 3, 0 },
                new[] { 2, 1 });

            Assert.AreEqual("AABBA", OrdenEjecucion(sim));
            VerificarTiempoEjecucion(sim, 1, 'A');
            VerificarTiempoEjecucion(sim, 3, 'B');
            VerificarTiempoEjecucion(sim, 5, 'A');
            VerificarResultado(sim, 'A', 2, 5);
            VerificarResultado(sim, 'B', 1, 3);
        }

        [TestMethod]
        public void RoundRobin_QuantumUno_RotaEntreProcesos()
        {
            var sim = SimularRR(1, 0,
                new[] { 2, 0 },
                new[] { 1, 0 });

            Assert.AreEqual("ABA", OrdenEjecucion(sim));
            VerificarResultado(sim, 'B', 1, 2);
            VerificarResultado(sim, 'A', 1, 3);
        }

        [TestMethod]
        public void RoundRobin_ProcesoConLlegadaTardia_EsperaSinEjecutarseAntes()
        {
            var sim = SimularRR(2, 0,
                new[] { 2, 2 });

            Assert.AreEqual("AA", OrdenEjecucion(sim));
            VerificarTiempoOcioso(sim, 1);
            VerificarTiempoOcioso(sim, 2);
            VerificarTiempoEjecucion(sim, 3, 'A');
            VerificarTiempoEjecucion(sim, 4, 'A');
            VerificarResultado(sim, 'A', 0, 2);
        }

        [TestMethod]
        public void Prioridades_NoApropiativo_AtiendeMenorValorDePrioridad()
        {
            var sim = SimularPrioridades(
                new[] { 3, 4, 0 }, // prioridad, CPU, llegada
                new[] { 1, 2, 0 },
                new[] { 2, 3, 0 });

            Assert.AreEqual("BBCCCAAAA", OrdenEjecucion(sim));
            VerificarResultado(sim, 'B', 0, 2);
            VerificarResultado(sim, 'C', 2, 5);
            VerificarResultado(sim, 'A', 5, 9);
        }

        [TestMethod]
        public void Prioridades_NoDesaloja_ConLlegadaPosterior()
        {
            var sim = SimularPrioridades(
                new[] { 1, 3, 0 },
                new[] { 1, 2, 2 });

            Assert.AreEqual("AAABB", OrdenEjecucion(sim));
            VerificarTiempoEjecucion(sim, 1, 'A');
            VerificarTiempoEjecucion(sim, 4, 'B');
            VerificarResultado(sim, 'A', 0, 3);
            VerificarResultado(sim, 'B', 1, 3);
        }
    }
}
