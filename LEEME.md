# Selection Sort · Proyecto final de Estructura de Datos

Solución de C# con .NET 10 para estudiar Selection Sort, visualizar la ejecución paso a paso y medir su rendimiento.

| Proyecto | Función |
| --- | --- |
| `SelectionSort.Core` | Ordenamiento genérico en el mismo arreglo, comparador opcional y contadores. |
| `SelectionSort.WinForms` | Demostración interactiva en Windows. Admite enteros, decimales, letras y palabras en ambos sentidos. |
| `SelectionSort.Benchmark` | Consola de pruebas con entradas aleatorias, ordenadas e invertidas. |

## Ejecutar en Windows

Instala el SDK de .NET 10. Para usar el IDE, abre `SelectionSort_WinForms.sln` en Visual Studio 2026 con la carga de trabajo **Desarrollo de escritorio de .NET**. Selecciona el proyecto WinForms o el benchmark como proyecto de inicio.

Desde la carpeta del repositorio, también puedes usar la CLI:

```powershell
dotnet build SelectionSort_WinForms.sln -c Release
dotnet run --project SelectionSort.WinForms -c Release
dotnet run --project SelectionSort.Benchmark -c Release
```

## Demostración de Windows Forms

Selecciona un tipo y una dirección. Usa **Ejemplo** o escribe entre 1 y 12 elementos y pulsa **Cargar / reiniciar**. Separa los valores con comas, punto y coma o espacios. Usa punto decimal, por ejemplo `2.75, -1.5, 0.25`. Letras y palabras se comparan según el orden de español de México, sin distinguir mayúsculas.

El resultado y los datos originales se muestran juntos. El tiempo, los ticks y los contadores corresponden a una ejecución del núcleo sin animación. Los botones **Anterior**, **Siguiente** y **Automático** recorren las instantáneas, y **C** e **I** muestran los contadores del paso actual.

El ejemplo original de la presentación contiene 10 números y, en ascendente, termina en 88 estados visuales, 45 comparaciones y 7 intercambios. El límite de 12 elementos es propio de la demostración, que conserva copias para poder retroceder.

## Benchmark reproducible

Por defecto prueba 100, 1,000 y 10,000 enteros distintos por escenario, en ascendente. Usa una semilla fija para barajar, una corrida de calentamiento y la mediana de tres mediciones por caso. Se genera y copia cada entrada antes de iniciar `Stopwatch`. La salida se valida fuera del intervalo medido.

Puedes pasar tamaños de 1 a 100,000 y cambiar la dirección con `--desc`:

```powershell
dotnet run --project SelectionSort.Benchmark -c Release -- 100 1000 10000
dotnet run --project SelectionSort.Benchmark -c Release -- --desc 100 1000
```

Los escenarios «ordenada» e «invertida» se definen respecto a la dirección elegida. Cada comparación entre dos claves suma una comparación y cada intercambio entre dos índices diferentes suma un intercambio. Con 50,000 elementos se realizan 1,249,975,000 comparaciones por corrida. Usa tamaños moderados para una demostración en vivo.

## Propiedades del núcleo

- Es iterativo, trabaja en el lugar y su versión por intercambio directo no es estable.
- Siempre realiza `n(n − 1)/2` comparaciones. Mejor, promedio y peor caso son Θ(n²) en comparaciones y tiempo bajo el supuesto de comparación de costo constante. Para palabras, el costo de cada comparación también depende de la longitud y del criterio elegido.
- Realiza entre 0 y `n − 1` intercambios, con O(1) de memoria auxiliar al ordenar sin observador.
- El historial de la app gráfica guarda instantáneas de tamaño O(n). En el peor caso puede almacenar O(n²) instantáneas, y por lo tanto O(n³) posiciones en el historial. La consola ejecuta el núcleo sin esas copias de seguimiento.

Para grabar, usa la [guía del video final](Guia_proyecto_final.md). La [guía paso a paso](Guia_para_exponer.md) documenta los 88 estados del ejemplo ascendente.
