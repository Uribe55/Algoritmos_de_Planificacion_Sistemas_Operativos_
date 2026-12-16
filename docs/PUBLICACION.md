# Procedimiento de publicación — CPU-Scheduling-Simulator

Este documento prepara la publicación del proyecto **sin ejecutar ninguna acción remota**. Ningún comando de este archivo se ejecutó durante la Fase 11.

## Nombre y descripción recomendados

- **Nombre del repositorio:** `CPU-Scheduling-Simulator`.
- **Descripción sugerida:** `Simulador académico en C# WinForms de planificación de CPU (FCFS, SJF, SRT, Round Robin y Prioridades), con documentación, pruebas MSTest y capturas reales.`
- **Topics sugeridos:** `csharp`, `winforms`, `dotnet-framework`, `operating-systems`, `cpu-scheduling`, `fcfs`, `sjf`, `srt`, `round-robin`, `priority-scheduling`.

## Estado de la rama local

- Rama lista: `integration/portfolio` (sobre `master` original).
- La rama agrega documentación, pruebas y correcciones puntuales de defectos demostrables, sin reescribir el historial original.
- Auditoría de secretos: se revisaron todas las referencias locales/remotas (`integration/portfolio`, `main`, `master`, `Resolucion_Alternativa`, `Resolucion_Alternativa_Resultados` y `origin/HEAD`) sin hallar credenciales, cadenas de conexión ni tokens. Solo aparecen falsos positivos en metadatos `.resx` y comentarios de `.gitignore`.
- Pruebas: 25/25 superadas con `dotnet test tests\PruebasUnitarias\PruebasUnitarias.csproj`.

## Procedimiento recomendado (a ejecutar por el titular, con autorización)

### Opción A — Publicar en el repositorio existente del titular

```powershell
# 1. Verificar que el trabajo local sigue limpio y con las pruebas en verde
git status -sb
dotnet test tests\PruebasUnitarias\PruebasUnitarias.csproj

# 2. Publicar la rama de portafolio (sin tocar master)
git push -u origin integration/portfolio

# 3. En GitHub, abrir un Pull Request de integration/portfolio hacia master
#    y fusionarlo cuando el titular lo apruebe.

# 4. Renombrar el repositorio a CPU-Scheduling-Simulator desde Settings.
# 5. Definir la rama predeterminada funcional (master con el PR fusionado,
#    o integration/portfolio si se decide publicar directamente esa rama).
# 6. Agregar descripción y topics en la página principal del repositorio.
```

### Opción B — Repositorio nuevo independiente

```powershell
# Crear un repositorio vacío CPU-Scheduling-Simulator en la cuenta del titular.
git remote add portfolio https://github.com/<usuario>/CPU-Scheduling-Simulator.git
git push -u portfolio integration/portfolio
# En GitHub: Settings > Branches > cambiar la rama predeterminada a
# integration/portfolio y verificar que el README y las capturas se muestran.
```

## Verificación posterior a la publicación

1. Abrir el repositorio en una ventana privada y comprobar que el README y las cuatro capturas cargan.
2. Confirmar que la rama predeterminada muestra el código compilable y las pruebas documentadas.
3. Revisar que no se haya publicado `bin/`, `obj/` ni archivos locales.
4. Mantener la atribución del equipo y la nota de que `integration/portfolio` contiene mejoras posteriores (documentación, pruebas y correcciones) al trabajo académico original.
