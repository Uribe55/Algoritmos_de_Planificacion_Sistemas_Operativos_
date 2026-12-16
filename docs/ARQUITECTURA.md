# Arquitectura

## Visión general

Aplicación WinForms de una sola capa ensamblada como `Algoritmos_de_Planificacion_.exe` (namespace raíz `Algoritmos_de_Planificacion_`, .NET Framework 4.7.2). No usa base de datos ni servicios externos.

```
Program.Main
  └─ Fmr_Seleccion
       ├─ Fmr_Prioridades ──► Fmr_ResolucionPrioridades
       ├─ Fmr_FCFS         ──► Fmr_Resolucion_FCFS
       ├─ Fmr_SJF          ──► Fmr_ResolucionSJF
       ├─ Fmr_SRT          ──► Fmr_Resolucion_SRT
       └─ Fmr_Round_Robin  ──► Fmr_Resolucion_Round_Robin
```

Cada algoritmo tiene un formulario de registro y un formulario de resolución:

1. El formulario de registro guarda los procesos en una estructura de cola (`Cola` o `ColaPrioridades`).
2. Al pulsar **Resolver**, valida que la cola no esté vacía, la clona con `ClonarCola()` (para no modificar la original) y abre el formulario de resolución pasando la cola clonada y, en Round Robin, el quantum y el cambio de contexto.
3. El formulario de resolución simula en el evento `Load`, llena `Dtg_Resolucion` (tiempo, ejecución, preparados) y `Dtg_Resultados` (proceso, tiempo de espera, tiempo de retorno, promedios).

## Estructuras de datos

### `Nodo` / `Cola` (FCFS, SJF, SRT, Round Robin)

- `Nodo`: `Proceso` (`char`), `TCpu` (`int`), `TLlegada` (`int`) y enlace `Direccion` (internal).
- `Cola`: lista enlazada simple con `frente`, `final` y un `contador` que asigna letras consecutivas desde `'A'` al crear nodos (`A`, `B`, ..., `Z`).
- Operaciones: `Encolar(tCpu, tLlegada)`, `Encolar(Nodo)`, `Desencolar()`, `DevolverFrente()`, `DevolverFinal()`, `ColaVacia()`, `ClonarCola()`.

### `NodoPrioridades` / `ColaPrioridades` (Prioridades)

- `NodoPrioridades`: añade `Prioridad` (`int`).
- `ColaPrioridades`: operaciones equivalentes a `Cola`, adaptadas a `NodoPrioridades`. `Desencolar()` devuelve `null` si la cola está vacía.

### `ResultadoProceso`

Clase pública sencilla definida en `Fmr_ResolucionPrioridades.cs` con `Proceso`, `TiempoEspera` y `TiempoRetorno`. La comparten todos los formularios de resolución.

## Convenciones de la simulación

- El tiempo avanza en unidades discretas (`contadorTiempo`).
- Los procesos de la cola inicial pasan a la cola de preparados cuando su `TLlegada < contadorTiempo`, de modo que un proceso que llega en `L` se ejecuta por primera vez en la fila `L+1`.
- Cada fila de `Dtg_Resolucion` muestra el instante, el proceso en ejecución con su tiempo de CPU restante (p. ej. `A5`) y los procesos preparados (p. ej. `B3 - C2`); `Ø` representa CPU inactiva.
- Los tiempos de retorno y espera se calculan al finalizar cada proceso con las fórmulas estándar: retorno = finalización − llegada; espera = retorno − CPU original.

## Pruebas

`tests/PruebasUnitarias` es un proyecto MSTest independiente (no está incluido en `Algoritmos_de_Planificacion_.sln`) que referencia el proyecto WinForms. Incluye pruebas de las estructuras `Cola` y `ColaPrioridades` y pruebas funcionales de los cinco simuladores que invocan el evento `Load` de cada formulario de resolución en un hilo STA y verifican el orden de ejecución, la línea de tiempo y los tiempos de espera/retorno mostrados en las tablas.
