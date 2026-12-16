# Algoritmos de Planificación de Sistemas Operativos

Aplicación de escritorio desarrollada en **C# con Windows Forms (.NET Framework 4.7.2)** para la asignatura de **Sistemas Operativos y Servidores**. Simula y resuelve cinco algoritmos clásicos de planificación de CPU, mostrando la línea de tiempo de ejecución, la cola de procesos preparados y los tiempos de espera y retorno de cada proceso.

> Proyecto académico de equipo. El código proviene de la rama `master` del repositorio original y se conserva en la rama `integration/portfolio` con documentación, pruebas y correcciones puntuales de defectos demostrables (ver `docs/ALGORITMOS.md`).

## Funcionalidades

| Algoritmo | Formulario de registro | Formulario de resolución |
|---|---|---|
| Prioridades (no apropiativo) | `Fmr_Prioridades` (declarada en `Form1.cs`) | `Fmr_ResolucionPrioridades` |
| FCFS (FIFO) | `Fmr_FCFS` | `Fmr_Resolucion_FCFS` |
| SJF (no apropiativo) | `Fmr_SJF` | `Fmr_ResolucionSJF` |
| SRT (apropiativo / shortest remaining time) | `Fmr_SRT` | `Fmr_Resolucion_SRT` |
| Round Robin | `Fmr_Round_Robin` | `Fmr_Resolucion_Round_Robin` |

- Menú de selección de algoritmo (`Fmr_Seleccion`).
- Registro de procesos con tiempo de CPU, prioridad (en Prioridades) y tiempo de llegada opcional (excepto en Round Robin, donde se activa con una casilla).
- Round Robin permite configurar el quantum y, opcionalmente, un costo de cambio de contexto.
- Tabla paso a paso con tiempo, proceso en ejecución y cola de preparados; tabla de resultados con tiempo de espera, tiempo de retorno y promedios.
- Botones para añadir procesos, limpiar la cola y volver al menú.

## Requisitos

- Windows.
- .NET Framework 4.7.2 (targeting pack de desarrollo).
- Para compilar desde línea de comandos: MSBuild de Visual Studio (probado con Visual Studio 18 Insiders). También puede abrirse `Algoritmos_de_Planificacion_.sln` en Visual Studio.
- Para ejecutar las pruebas unitarias: .NET SDK con soporte para `net472` (probado con .NET SDK 11) o `vstest.console.exe`; las pruebas usan MSTest y restauran paquetes desde NuGet.org.

No requiere paquetes NuGet para compilar la aplicación; el proyecto de pruebas requiere `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter` y `MSTest.TestFramework`.

## Compilación

Con MSBuild:

```powershell
MSBuild.exe Algoritmos_de_Planificacion_.sln /p:Configuration=Debug
```

El ejecutable se genera en `bin\Debug\Algoritmos_de_Planificacion_.exe`.

También puede compilarse con `dotnet build Algoritmos_de_Planificacion_.sln` en equipos que tengan el targeting pack de .NET Framework 4.7.2.

## Ejecución

1. Abrir `Algoritmos_de_Planificacion_.sln` en Visual Studio y ejecutar (F5), o ejecutar `bin\Debug\Algoritmos_de_Planificacion_.exe`.
2. En el menú desplegable, elegir el algoritmo.
3. Añadir procesos con los botones de cada formulario.
4. Pulsar **Resolver** para abrir la ventana de simulación con la línea de tiempo y los resultados.

## Pruebas

Las pruebas se encuentran en `tests/PruebasUnitarias`:

```powershell
dotnet test tests\PruebasUnitarias\PruebasUnitarias.csproj
```

Resultado registrado el 2026-12-15 (equipo de desarrollo, Windows, .NET SDK 11.0.100-rc.3, MSBuild de VS 18 Insiders):

- Compilación de la solución: correcta (Debug, AnyCPU).
- Pruebas: **25 superadas, 0 fallidas, 0 omitidas**.
  - `ColaPruebas` (7) y `ColaPrioridadesPruebas` (7): estructuras de cola.
  - `SimuladorPruebas` (11): casos conocidos de FCFS, SJF, SRT, Round Robin y Prioridades; verifican orden de ejecución, línea de tiempo y tiempos de espera/retorno.

Al verificar los simuladores se corrigieron defectos demostrables del código original (documentados en `docs/ALGORITMOS.md`): la incorporación de procesos un instante antes de su llegada, el cálculo de tiempos con compensaciones `+1` según la llegada, el desalojo tardío en SRT cuando un proceso llegaba en el mismo instante y la falta de validación de cola vacía en Prioridades. Ver `docs/ARQUITECTURA.md` y `docs/ALGORITMOS.md`.

## Arquitectura

- `Program.cs`: punto de entrada; inicia `Fmr_Seleccion`.
- `Fmr_Seleccion`: menú que abre el formulario de registro del algoritmo elegido.
- `Fmr_<Algoritmo>`: registro de procesos en `Cola` o `ColaPrioridades`; al resolver, clona la cola y abre la ventana de simulación.
- `Fmr_Resolucion<Algoritmo>`: simulación paso a paso y cálculo de resultados.
- `Nodo.cs`, `Cola.cs`: nodo y cola enlazada simple para FCFS, SJF, SRT y Round Robin.
- `NodoPrioridades.cs`, `ColaPrioridades.cs`: nodo y cola enlazada con prioridad para el algoritmo de Prioridades.
- `ResultadoProceso` (declarada en `Fmr_ResolucionPrioridades.cs`): DTO con proceso, tiempo de espera y tiempo de retorno.

Detalle en [`docs/ARQUITECTURA.md`](docs/ARQUITECTURA.md) y descripción de cada algoritmo en [`docs/ALGORITMOS.md`](docs/ALGORITMOS.md).

## Estructura del repositorio

```
Algoritmos_de_Planificacion_.sln / .csproj   Proyecto WinForms (.NET Framework 4.7.2)
Fmr_*.cs / *.Designer.cs / *.resx            Formularios de registro y resolución
Cola.cs, Nodo.cs                             Estructuras para FCFS, SJF, SRT y Round Robin
ColaPrioridades.cs, NodoPrioridades.cs       Estructuras para Prioridades
Form1.cs                                     Declara la clase Fmr_Prioridades
docs/                                        Documentación de arquitectura y algoritmos
tests/PruebasUnitarias/                      Pruebas de caracterización (MSTest)
Resources/                                   Recursos gráficos (icono de volver)
```

## Limitaciones conocidas

- Solo funciona en Windows (Windows Forms sobre .NET Framework 4.7.2).
- La lógica de simulación está acoplada al código de los formularios; las pruebas funcionales la ejercitan invocando el evento `Load` de cada formulario en un hilo STA.
- `Form1.cs` contiene la clase `Fmr_Prioridades` (el nombre del archivo no coincide con la clase).
- En `Form1.cs` existen dos manejadores duplicados (`btnLimpiar_Click` y `btnLimpiar_Click_1`).
- La navegación entre ventanas usa `Show()`/`Hide()` y `Application.Exit()` para salir.
- No se encontró documentación original del proyecto.
- No se definió una licencia en el repositorio original; no se añadió ninguna.
- En el algoritmo **Round Robin**, registrar procesos con tiempos de llegada no ordenados cronológicamente puede provocar inconsistencias en la gestión de la cola de procesos preparados. Se recomienda registrar los procesos en orden ascendente de llegada. Esta limitación se conserva como parte del alcance académico original.

## Capturas

![Ventana de selección de método](docs/screenshots/menu_principal.png)

*Captura real tomada el 2026-12-15 ejecutando `bin\Debug\Algoritmos_de_Planificacion_.exe`. Muestra la ventana inicial de selección del método de planificación.*

![Registro de procesos FCFS](docs/screenshots/registro_fcfs.png)

*Formulario de registro de FCFS con cuatro procesos ficticios (A: 5, B: 3, C: 1, D: 4) y sus tiempos de llegada.*

![Resultados FCFS](docs/screenshots/resultado_fcfs.png)

*Ventana de resolución de FCFS con la línea de tiempo, la cola de preparados y los tiempos de espera, retorno y promedios.*

## Contribuciones (según el historial Git de `master`)

| Autor (tal como figura en Git) | Commits sin merges | Aportes principales |
|---|---|---|
| `Uribe <Uribe@DESKTOP-9P6DTM6>` | 32 | Estructura base, formularios de registro, Prioridades, resolución FCFS, selección, validaciones, navegación y refactorización |
| `Uribe55 <160688488+Uribe55@users.noreply.github.com>` | 1 | Commit inicial del README (rama `main`) |
| `cebicheman06` | 12 | SJF, SRT, Round Robin, correcciones de Prioridades, resultados y botón Limpiar |

Los commits de documentación y pruebas de `integration/portfolio` son posteriores a los autores originales. Las identidades `Uribe` y `Uribe55` se mantienen separadas en la documentación del portafolio hasta confirmación expresa.
