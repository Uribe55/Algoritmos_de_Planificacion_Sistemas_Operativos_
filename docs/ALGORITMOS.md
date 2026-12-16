# Algoritmos implementados

Descripción del comportamiento observable en el código de cada formulario de resolución. Todos reciben procesos con tiempo de CPU (mínimo 1) y tiempo de llegada (0 si no se especifica en el registro).

## Convenciones de tiempo y resultados

- El tiempo avanza en unidades discretas. La fila `t` de la línea de tiempo representa el intervalo que finaliza en el instante `t`; la primera unidad de CPU se muestra en `t = 1`.
- Un proceso con tiempo de llegada `L` está disponible para ejecutarse por primera vez en el intervalo `[L, L+1)`, que se muestra en la fila `L+1`. Antes de ese instante la CPU permanece inactiva si no hay otros procesos listos.
- Tiempo de retorno = instante de finalización − tiempo de llegada.
- Tiempo de espera = tiempo de retorno − tiempo de CPU original (nunca negativo).
- Estas fórmulas se aplicaron de forma uniforme en los cinco algoritmos tras corregir cálculos de compensación `+1` que dependían de si el tiempo de llegada era distinto de 0.

## Prioridades (no apropiativo)

- Código: `Form1.cs` (`Fmr_Prioridades`) y `Fmr_ResolucionPrioridades.cs`.
- En cada instante se elige de la cola de preparados el proceso con **menor valor de prioridad** (número más pequeño = mayor prioridad). En empate se elige el de menor tiempo de llegada.
- El proceso se ejecuta hasta terminar; no hay desalojo.
- Ordena la cola de preparados mostrada por prioridad y tiempo de llegada.
- El botón **Resolver** valida que la cola no esté vacía, igual que el resto de formularios.

## FCFS (First Come, First Served)

- Código: `Fmr_FCFS.cs` y `Fmr_Resolucion_FCFS.cs`.
- Se atiende al proceso listo con menor tiempo de llegada; en caso de empate se respeta el orden de la cola.
- No hay desalojo: el proceso ejecuta hasta completar su tiempo de CPU.
- Si no hay procesos listos, se registran filas de CPU inactiva hasta la siguiente llegada.

## SJF (Shortest Job First, no apropiativo)

- Código: `Fmr_SJF.cs` y `Fmr_ResolucionSJF.cs`.
- Entre los procesos listos se elige el de **menor tiempo de CPU**; empate por menor tiempo de llegada.
- No hay desalojo mientras el proceso está en ejecución.

## SRT (Shortest Remaining Time, apropiativo)

- Código: `Fmr_SRT.cs` y `Fmr_Resolucion_SRT.cs`.
- En cada instante se ejecuta el proceso listo con menor tiempo de CPU restante.
- Si aparece en preparados un proceso con menor tiempo restante que el que está ejecutándose, se produce desalojo: el proceso en ejecución vuelve a la cola de preparados.
- Los desalojos se evalúan al inicio de cada intervalo de tiempo, incluidos los procesos que llegan justo en ese instante.

## Round Robin

- Código: `Fmr_Round_Robin.cs` y `Fmr_Resolucion_Round_Robin.cs`.
- Cada proceso recibe un **quantum** configurable (mínimo 1). Si no termina dentro del quantum, vuelve al final de la cola de preparados.
- Permite activar un **cambio de contexto** configurable: por cada unidad de cambio de contexto se registra una fila `CTX` en la línea de tiempo sin ejecutar procesos.
- Durante cada unidad de tiempo se incorporan a preparados los procesos cuya llegada ya ocurrió.

## Notas

- Las letras de proceso (`A`, `B`, ...) se asignan automáticamente al encolar, hasta un máximo de 26 procesos por simulación (alfabeto `A-Z`), comportamiento actual de `Cola.CrearNodo`/`ColaPrioridades.CrearNodo`.
- El símbolo `⌀` en la columna de ejecución indica CPU inactiva.
- Los resultados muestran promedios con dos decimales cuando hay al menos un proceso.
- La simulación se dispara al cargar el formulario de resolución; volver abre de nuevo el formulario de registro.
