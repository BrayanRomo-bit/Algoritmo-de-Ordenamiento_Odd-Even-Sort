# Análisis y Benchmarking de Algoritmos de Ordenamiento: Odd-Even Sort (.NET 10)

Proyecto Final — **Estructura de Datos** | **Ingeniería en Informática** | **TecNM Campus Monclova**  
**Alumno:** Brayan Giovanni Tovar Romo

## Descripción General

Implementación propia desde cero del algoritmo **Odd-Even Sort** (*Brick Sort* / *Ordenamiento Par-Impar*) en **C# (.NET 10)**, acompañado de una aplicación de consola para pruebas de estrés (*benchmarking*), una aplicación de escritorio en Windows Forms con gráfica de barras paso a paso en reproducción lenta, y una suite de pruebas unitarias.

El ordenamiento principal no utiliza `Array.Sort()`, `List<T>.Sort()` ni LINQ `OrderBy()`. `Array.Sort()` se emplea únicamente como referencia externa de validación y comparación en las métricas de rendimiento.

## Características Principales

- **Implementación genérica desde cero:** Soporte mediante `where T : IComparable<T>`, `Comparison<T>`, `IComparer<T>` e `IList<T>` para `int`, `double`, `decimal`, `char` y `string`.
- **Direccionalidad:** Soporte para orden **Ascendente** (`0 → 9`, `A → Z`) y **Descendente** (`9 → 0`, `Z → A`).
- **Instrumentación exacta:** Contadores exactos de comparaciones, intercambios, pasadas y ciclos completos, además de medición de tiempo en milisegundos y *ticks* con `System.Diagnostics.Stopwatch`.
- **Visualización interactiva lenta (Windows Forms):** Gráfica de barras con código de color por fase (**Impar**, **Par**, **Intercambio**, **Ordenado**) y controles `Inicio`, `Atras`, `Reproducir` / `Pausar`, `Siguiente`, `Final` y selector de velocidad (`1500 ms` a `150 ms`).
- **Benchmarking en Consola:** Pruebas en compilación `Release` para `100`, `1,000`, `10,000`, `50,000` (y `100,000`) elementos en escenarios `Ordenado`, `Casi Ordenado`, `Aleatorio` e `Invertido`, más tabla multi-tipo y correlación empírica con Big O.

## Complejidad Algorítmica

| Escenario | Complejidad Temporal | Comparaciones | Intercambios |
| :--- | :--- | :--- | :--- |
| **Mejor caso** (arreglo ordenado) | $\Omega(n)$ | $n - 1$ | $0$ |
| **Caso promedio** (datos aleatorios) | $\Theta(n^2)$ | $\approx n^2 / 2$ | $\approx n(n - 1) / 4$ |
| **Peor caso** (arreglo invertido) | $O(n^2)$ | $\approx n^2 / 2$ | $n(n - 1) / 2$ |
| **Complejidad espacial** | $O(1)$ | — | *In-place*, iterativo |

## Organización de la Solución

La solución (`Algoritmo de Ordenamiento_Odd-Even Sort.slnx`) está dividida por carpetas según la responsabilidad de cada clase:

1. **`OddEvenSort.Core`** (`net10.0`)
   - `Algorithms/OddEvenSorter.cs`
   - `Models/`: `SortDirection.cs`, `DataScenario.cs`, `SupportedDataType.cs`, `SortStep.cs`, `SortMetrics.cs`
   - `Data/`: `DatasetGenerator.cs`, `DatasetParser.cs`
2. **`OddEvenSort.ConsoleBenchmark`** (`net10.0`)
   - `Benchmarks/`: `BenchmarkRow.cs`, `BenchmarkRunner.cs`
   - `UI/`: `ConsoleMenu.cs`
   - `Program.cs`
3. **`Algoritmo de Ordenamiento_Odd-Even Sort`** (`net10.0-windows`)
   - `Forms/`: `Form1.cs`, `Form1.Designer.cs`, `Form1.resx`
   - `Rendering/`: `SortChartRenderer.cs`
   - `Program.cs`
4. **`OddEvenSort.Tests`** (`net10.0`)
   - `Algorithms/OddEvenSorterTests.cs`
   - `Data/DatasetParserTests.cs`
5. **`Samples/`**
   - `datos_ejemplo_enteros.txt` y `datos_ejemplo_palabras.txt`

## Compilación y Ejecución

```powershell
# Compilar toda la solución en Release
dotnet build "Algoritmo de Ordenamiento_Odd-Even Sort.slnx" --configuration Release

# Ejecutar pruebas unitarias (17 pruebas)
dotnet test "OddEvenSort.Tests\OddEvenSort.Tests.csproj" --configuration Release

# Ejecutar Benchmark de Consola (menú interactivo)
dotnet run --configuration Release --project "OddEvenSort.ConsoleBenchmark\OddEvenSort.ConsoleBenchmark.csproj"

# Ejecutar Benchmark de Consola en modo automático (100 a 50,000 elementos)
dotnet run --configuration Release --project "OddEvenSort.ConsoleBenchmark\OddEvenSort.ConsoleBenchmark.csproj" -- --auto

# Ejecutar Aplicación de Escritorio Windows Forms
dotnet run --configuration Release --project "Algoritmo de Ordenamiento_Odd-Even Sort\Algoritmo de Ordenamiento_Odd-Even Sort.csproj"
```
