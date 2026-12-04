# Análisis y Benchmarking de Algoritmos de Ordenamiento: Odd-Even Sort (.NET 10)

Proyecto Final — **Estructura de Datos** | **Ing. en Informática** | **TecNM Campus Monclova**

## Estructura de la Solución

La solución (`Algoritmo de Ordenamiento_Odd-Even Sort.slnx`) está organizada bajo **.NET 10** en cuatro proyectos:

1. **`OddEvenSort.Core`** (Biblioteca de clases compartida, `net10.0`):
   - `OddEvenSorter`: Implementación propia desde cero del algoritmo **Odd-Even Sort (Brick Sort / Par-Impar)** sin uso de `Array.Sort`, `List<T>.Sort` ni LINQ `OrderBy` para el ordenamiento principal.
   - Soporte genérico mediante `where T : IComparable<T>`, `Comparison<T>` e `IComparer<T>` compatible con `int`, `double`, `decimal`, `char` y `string`.
   - Direccionalidad `SortDirection.Ascending` y `SortDirection.Descending`.
   - Instrumentación exacta con `System.Diagnostics.Stopwatch` (`ElapsedMilliseconds`, `ElapsedTicks`), contadores de comparaciones, intercambios, pasadas y ciclos completos.
   - `DatasetGenerator` y `DatasetParser` para generación y carga de conjuntos de datos.
   - `ValidateAgainstReference`: validación externa comparando contra `Array.Sort` exclusivamente como referencia de verificación.

2. **`OddEvenSort.ConsoleBenchmark`** (Aplicación de Consola, `net10.0`):
   - Ejecución rápida de pruebas de estrés con volúmenes grandes (`100`, `1,000`, `10,000`, `50,000`, y opción extendida de `100,000` elementos).
   - Escenarios: `Ordenado`, `Casi Ordenado`, `Aleatorio` e `Invertido`.
   - Benchmark multi-tipo (`int`, `double`, `decimal`, `char`, `string`) en Ascendente y Descendente.
   - Tabla de correlación entre teoría asintótica ($\Omega(n)$, $\Theta(n^2)$, $O(n^2)$) y métricas empíricas.

3. **`Algoritmo de Ordenamiento_Odd-Even Sort`** (Aplicación de Escritorio Windows Forms, `net10.0-windows`):
   - Interfaz visual diseñada íntegramente en `Form1.Designer.cs` (compatible con `Form1.cs [Design]`).
   - Generación de datos, entrada manual o carga de archivos (`.txt` / `.csv`), comparación visual Lista Original vs Lista Ordenada, traza paso a paso de fases Impar/Par (hasta 30 elementos) y tarjetas de métricas en tiempo real.

4. **`OddEvenSort.Tests`** (Pruebas unitarias xUnit, `net10.0`):
   - 16 pruebas que validan exactitud multi-tipo, direccionalidad, estabilidad, casos límite, mejor/peor caso teórico y análisis de entradas.

## Ejecución Rápida

```powershell
# Ejecutar pruebas unitarias
dotnet test "OddEvenSort.Tests\OddEvenSort.Tests.csproj" --configuration Release

# Ejecutar Benchmark de Consola (menú interactivo)
dotnet run --configuration Release --project "OddEvenSort.ConsoleBenchmark\OddEvenSort.ConsoleBenchmark.csproj"

# Ejecutar Benchmark de Consola en modo automático (hasta 50,000 elementos)
dotnet run --configuration Release --project "OddEvenSort.ConsoleBenchmark\OddEvenSort.ConsoleBenchmark.csproj" -- --auto

# Ejecutar Aplicación de Escritorio Windows Forms
dotnet run --configuration Release --project "Algoritmo de Ordenamiento_Odd-Even Sort\Algoritmo de Ordenamiento_Odd-Even Sort.csproj"
```
