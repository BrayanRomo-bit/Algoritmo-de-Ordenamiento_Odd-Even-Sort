# Análisis y Benchmarking de Algoritmos de Ordenamiento: Odd-Even Sort (.NET 10)

Proyecto Final — **Estructura de Datos** | **Ing. en Informática** | **TecNM Campus Monclova**

## Organización de la Solución por Carpetas y Clases

La solución (`Algoritmo de Ordenamiento_Odd-Even Sort.slnx`) está organizada bajo **.NET 10** en cuatro proyectos y carpetas temáticas:

1. **`OddEvenSort.Core`** (Biblioteca de clases compartida, `net10.0`):
   - `Algorithms/OddEvenSorter.cs`: Implementación propia desde cero de **Odd-Even Sort** (`where T : IComparable<T>`, `Comparison<T>`, `IComparer<T>`, `IList<T>`), direccionalidad Ascendente/Descendente, instrumentación con `Stopwatch` y validación contra `Array.Sort` como referencia.
   - `Models/`: `SortDirection.cs`, `DataScenario.cs`, `SupportedDataType.cs`, `SortStep.cs` y `SortMetrics.cs`.
   - `Data/`: `DatasetGenerator.cs` y `DatasetParser.cs`.

2. **`OddEvenSort.ConsoleBenchmark`** (Aplicación de Consola, `net10.0`):
   - `Benchmarks/`: `BenchmarkRow.cs` y `BenchmarkRunner.cs` (pruebas de `100` a `100,000` elementos en escenarios `Ordenado`, `Casi Ordenado`, `Aleatorio`, `Invertido`, benchmark multi-tipo y correlación Big O).
   - `UI/`: `ConsoleMenu.cs`.
   - `Program.cs`: Punto de entrada y modos automáticos (`--auto`, `--full`, `--quick`).

3. **`Algoritmo de Ordenamiento_Odd-Even Sort`** (Aplicación de Escritorio Windows Forms, `net10.0-windows`):
   - `Forms/`: `Form1.cs`, `Form1.Designer.cs` (diseño limpio desde `Form1.cs [Design]`) y `Form1.resx`.
   - `Rendering/`: `SortChartRenderer.cs` (gráfica de barras con fases Impar/Par e intercambios en reproducción lenta).
   - `Program.cs`: Punto de entrada WinForms.

4. **`OddEvenSort.Tests`** (Pruebas unitarias xUnit, `net10.0`):
   - `Algorithms/OddEvenSorterTests.cs` y `Data/DatasetParserTests.cs` (17 pruebas unitarias).

5. **`Samples/`**:
   - `datos_ejemplo_enteros.txt` y `datos_ejemplo_palabras.txt` para carga rápida en Windows Forms.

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
