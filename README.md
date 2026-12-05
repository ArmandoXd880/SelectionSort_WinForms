# Selection Sort

Proyecto de **Estructura de Datos** del TecNM Campus Monclova. Implementa el ordenamiento por selección en C# con .NET 10 e incluye una demostración paso a paso en Windows Forms y un benchmark de consola.

## Estructura de la solución

| Proyecto | Función |
| --- | --- |
| [SelectionSort.Core](SelectionSort.Core) | Implementa `Sort<T>` con un delegado `Comparison<T>` opcional y contadores de comparaciones e intercambios. |
| [SelectionSort.WinForms](SelectionSort.WinForms) | Ordena `int`, `double`, `char` y `string` en ambos sentidos. Muestra la entrada, la salida, los índices y las métricas. |
| [SelectionSort.Benchmark](SelectionSort.Benchmark) | Mide el ordenamiento de enteros con entradas aleatorias, ordenadas e invertidas. |

## Compilar y ejecutar

Se requiere el **SDK de .NET 10**. La interfaz Windows Forms se ejecuta en Windows. Para usar el IDE, abre [SelectionSort_WinForms.sln](SelectionSort_WinForms.sln) en Visual Studio 2026 con la carga de trabajo **Desarrollo de escritorio de .NET**.

Desde la raíz del repositorio en Windows, compila la solución y ejecuta la aplicación que quieras probar.

```powershell
dotnet build SelectionSort_WinForms.sln -c Release
dotnet run --project SelectionSort.WinForms -c Release
dotnet run --project SelectionSort.Benchmark -c Release
```

## Demostración en Windows Forms

1. Selecciona el tipo de dato y el sentido del ordenamiento.
2. Pulsa **Ejemplo** o escribe entre 1 y 12 valores y presiona **Cargar / reiniciar**. Usa punto decimal, como en `2.75, -1.5, 0.25`.
3. Usa **Anterior**, **Siguiente** o **Automático** para recorrer la traza. La parte superior muestra las métricas totales y la parte inferior los contadores del paso actual.

El ejemplo ascendente de 10 enteros genera **88 estados visuales, 45 comparaciones y 7 intercambios**. La traza se construye fuera de la medición del tiempo.

## Benchmark

La configuración predeterminada prueba **100, 1 000 y 10 000 enteros** por escenario en ascendente. Usa una semilla fija, una corrida de calentamiento y la mediana de tres mediciones. `Stopwatch` mide el núcleo en ticks y milisegundos. El ejecutable valida la salida y los contadores después de detener el cronómetro.

Para indicar tamaños concretos o cambiar a descendente, pasa los argumentos después de `--`.

```powershell
dotnet run --project SelectionSort.Benchmark -c Release -- 100 1000 10000
dotnet run --project SelectionSort.Benchmark -c Release -- --desc 100 1000
```

| Elementos | Comparaciones en cada escenario |
| ---: | ---: |
| 100 | 4 950 |
| 1 000 | 499 500 |
| 10 000 | 49 995 000 |

## Propiedades de Selection Sort

El núcleo implementa la selección y los intercambios con bucles propios. Para `n` elementos realiza `n(n − 1) / 2` comparaciones y hasta `n − 1` intercambios. El tiempo es **Θ(n²)** en el mejor, promedio y peor caso cuando comparar dos claves tiene costo constante.

La implementación es iterativa, ordena en el mismo arreglo y es inestable. El núcleo usa **O(1)** de memoria auxiliar al ejecutarse sin el historial de la animación.
