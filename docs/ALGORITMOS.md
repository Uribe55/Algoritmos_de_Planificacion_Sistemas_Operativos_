# Algoritmos implementados

Descripción del comportamiento observable en el código de cada formulario de resolución. Todos reciben procesos con tiempo de CPU y tiempo de llegada (0 si no se especifica en el registro).

## Prioridades (no apropiativo)

- Código: `Form1.cs` (`Fmr_Prioridades`) y `Fmr_ResolucionPrioridades.cs`.
- En cada instante se elige de la cola de preparados el proceso con **menor valor de prioridad** (número más pequeño = mayor prioridad). En empate se elige el de menor tiempo de llegada.
- El proceso se ejecuta hasta terminar; no hay desalojo.
- Ordena la cola de preparados mostrada por prioridad y tiempo de llegada.
- El cálculo de tiempo de retorno/espera ajusta en +1 los procesos con tiempo de llegada distinto de 0.

## FCFS (First Come, First Served)

- Código: `Fmr_FCFS.cs` y `Fmr_Resolucion_FCFS.cs`.
- Se atiende al proceso listo con menor tiempo de llegada; en caso de empate se respeta el orden de la cola.
- No hay desalojo: el proceso ejecuta hasta completar su tiempo de CPU.

## SJF (Shortest Job First, no apropiativo)

- Código: `Fmr_SJF.cs` y `Fmr_ResolucionSJF.cs`.
- Entre los procesos listos se elige el de **menor tiempo de CPU**; empate por menor tiempo de llegada.
- No hay desalojo mientras el proceso está en ejecución.

## SRT (Shortest Remaining Time, apropiativo)

- Código: `Fmr_SRT.cs` y `Fmr_Resolucion_SRT.cs`.
- En cada instante se ejecuta el proceso listo con menor tiempo de CPU restante.
- Si aparece en preparados un proceso con menor tiempo restante que el que está ejecutándose (y con tiempo de llegada anterior al instante actual), se produce desalojo: el proceso en ejecución vuelve a la cola de preparados.
- Acumula tiempos de espera para el cálculo de resultados.

## Round Robin

- Código: `Fmr_Round_Robin.cs` y `Fmr_Resolucion_Round_Robin.cs`.
- Cada proceso recibe un **quantum** configurable (mínimo 1). Si no termina dentro del quantum, vuelve al final de la cola de preparados.
- Permite activar un **cambio de contexto** configurable: por cada unidad de cambio de contexto se registra una fila `CTX` en la línea de tiempo sin ejecutar procesos.
- Durante cada unidad de tiempo se incorporan a preparados los procesos cuya llegada ya ocurrió.

## Notas

- Las letras de proceso (`A`, `B`, ...) se asignan automáticamente al encolar, hasta un máximo de 26 procesos por simulación (alfabeto `A-Z`), comportamiento actual de `Cola.CrearNodo`/`ColaPrioridades.CrearNodo`.
- El valor `Ø` en la columna de ejecución indica CPU inactiva.
- Los resultados muestran promedios con dos decimales cuando hay al menos un proceso.
- La simulación se dispara al cargar el formulario de resolución; volver abre de nuevo el formulario de registro.
