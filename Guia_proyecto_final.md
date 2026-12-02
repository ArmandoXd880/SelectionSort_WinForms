# Guía de grabación · Selection Sort

**Duración objetivo de 17 minutos.** Graba en 1080p como mínimo y comprueba el audio antes de empezar. Ten abiertos Canva, el código y las dos aplicaciones. Haz primero toda la parte de presentación y luego cambia al código y a las demostraciones.

| Tiempo | Sección | Qué mostrar |
| --- | --- | --- |
| 0:00–1:30 | Portada e introducción | Portada de Canva |
| 1:30–5:45 | Fundamento y propiedades | Diapositivas 2–4 y una pasada de la animación |
| 5:45–7:45 | Usos y limitaciones | Diapositiva 95 |
| 7:45–10:00 | Complejidad | Diapositivas 92–94 |
| 10:00–13:00 | Código en C# | Solución y archivos del motor, WinForms y consola |
| 13:00–17:00 | Demostración y conclusión | WinForms, después consola |

## 0:00–1:30 · Portada e introducción

**En pantalla.** Abre la portada.

**Qué decir.** «Soy [tu nombre], de Ingeniería en Informática en el TecNM Campus Monclova. Para Estructura de Datos voy a explicar Selection Sort, o método de ordenamiento por selección. Primero voy a mostrar cómo funciona. Después voy a probarlo con distintos tipos de datos y a medir qué pasa cuando aumenta el tamaño del arreglo».

«Para la prueba voy a observar dos cosas diferentes. Una es cuántas veces tengo que decidir cuál de dos elementos va primero. Otra es cuántas veces realmente los muevo. Al final podremos ver si tener los datos ordenados de antemano ahorra trabajo y en cuál de esos dos contadores se nota».

## 1:30–5:45 · Fundamento y propiedades

**En pantalla.** Usa las diapositivas 2 a 4 para identificar `i`, `j` y `min`. Recorre la primera pasada con las diapositivas 5 a 21. Muestra cómo 29, 10, 7, 3 y 1 van quedando como candidatos. Señala el intercambio de 29 con 1 y usa la diapositiva 22 para mostrar que la segunda pasada empieza en la casilla siguiente. Salta al resultado en la 92.

**Qué decir.** «En cada pasada busco el menor de los números pendientes. `i` indica dónde quedará. `j` recorre los candidatos y `min` guarda el índice del menor visto. Actualizo ese índice mientras busco. Cuando termino de revisar, hago como máximo un intercambio. En descendente hago lo mismo buscando el mayor».

«Este método es **iterativo** porque usa dos bucles. El núcleo es **in-place** porque intercambia posiciones dentro del mismo arreglo. La versión por intercambios es **no estable**. Si tengo [2A, 2B, 1], el primer intercambio deja [1, 2B, 2A]. A y B tenían la misma clave y su orden relativo cambió».

## 5:45–7:45 · Usos y limitaciones

**En pantalla.** Diapositiva 95.

**Qué decir.** «Funciona bien para enseñar y puede servir con arreglos pequeños, poca memoria auxiliar o cuando mover los datos es costoso. Como hace a lo mucho un intercambio por pasada, el número de intercambios crece linealmente. Con arreglos grandes empieza a pesar el número de comparaciones. Incluso si el arreglo está casi ordenado, sigue revisando toda la zona pendiente. Si también necesito conservar el orden de elementos con claves iguales, esta variante no sería la opción adecuada».

**Para completar el tiempo.** Contrasta dos situaciones. Con diez elementos, la fórmula da 45 comparaciones y el algoritmo es sencillo de seguir. Con diez mil ya son casi 50 millones. Explica por qué una lista casi ordenada puede ahorrar intercambios mientras conserva toda la búsqueda del candidato.

## 7:45–10:00 · Complejidad

**En pantalla.** Muestra los 45 del ejemplo final. Después señala la fórmula y la tabla de la presentación.

**Qué decir.** «Con 10 elementos hago 9 comparaciones en la primera pasada, 8 en la segunda y así hasta 1. Eso da 45. Para n elementos, la suma es n(n − 1) / 2. Esa cuenta vale aunque los datos ya estén en orden, porque tengo que confirmar el candidato revisando cada elemento pendiente».

«Para el mejor caso puedo dar la cota inferior Ω(n²), para el promedio la cota ajustada Θ(n²) y para el peor la cota superior O(n²). La cuenta exacta da Θ(n²) para los tres casos cuando comparar cuesta tiempo constante. El número de intercambios sí depende de la entrada. La memoria auxiliar del núcleo es O(1), y la demo ocupa memoria aparte porque conserva estados».

## 10:00–13:00 · Código en C# .NET 10

**En pantalla.** Abre los tres proyectos en la solución. En `SelectionSort.Core/SelectionSorter.cs`, señala la firma genérica, los bucles, la condición por dirección, el intercambio y los contadores. Después abre `SelectionSort.WinForms/SelectionEngine.cs` y `SelectionSort.Benchmark/Program.cs`.

**Qué decir.**

1. «La misma función `Sort<T>` sirve para distintos tipos. Si no paso un comparador, se usa `Comparer<T>.Default`. Para las letras y las palabras, WinForms pasa un comparador de español de México. Las cuatro entradas llegan al núcleo como `int`, `double`, `char` y `string`».
2. «Si el comparador da negativo, el elemento que estoy revisando es menor. En ascendente busco un resultado menor que cero. En descendente busco uno mayor que cero».
3. «Sumo una comparación por llamada al comparador. Sumo un intercambio si el candidato quedó en un índice distinto de `i`. WinForms usa el observador para construir los pasos. El cronómetro mide la corrida sin observador. La consola genera el conjunto, lo copia, mide y luego valida el resultado».

## 13:00–15:00 · Demostración de WinForms

**En pantalla.** En cada tipo, carga el ejemplo y elige ambos sentidos. Utiliza la fila de resultados para enseñar los ocho casos rápidamente. Muestra un par de clics en **Siguiente** durante el primer caso.

| Tipo | Entrada | Ascendente | Descendente |
| --- | --- | --- | --- |
| Enteros | 29, 10, 14, 7, 25, 3, 18, 1, 12, 5 | 1, 3, 5, 7, 10, 12, 14, 18, 25, 29 | 29, 25, 18, 14, 12, 10, 7, 5, 3, 1 |
| Decimales | 2.75, -1.5, 0.25 | -1.5, 0.25, 2.75 | 2.75, 0.25, -1.5 |
| Letras | C, A, B | A, B, C | C, B, A |
| Palabras | sol, ave, luna | ave, luna, sol | sol, luna, ave |

**Qué decir.** «Arriba se ven la entrada y la salida juntas. También están el tiempo y los contadores de la corrida completa. Abajo se puede seguir cada comparación paso a paso».

## 15:00–17:00 · Consola y conclusión

**En pantalla.** Abre una terminal en la raíz del repositorio. Ejecuta `dotnet run --project SelectionSort.Benchmark -c Release --no-build` después de compilar la solución. Agranda la letra de la terminal para que se lean las columnas de milisegundos, ticks, comparaciones e intercambios.

**Qué decir.** «Medí la mediana de tres corridas por escenario. Con 100 elementos salen 4,950 comparaciones. Con 1,000 salen 499,500 y con 10,000 salen 49,995,000. Al multiplicar el tamaño por diez, las comparaciones se acercan a cien veces más. En cada tamaño la cantidad es la misma para las tres entradas».

**Señala los milisegundos de tu propia corrida.** «En esta máquina, el tiempo pasó de [lee un resultado] a [lee el resultado del mismo escenario en el siguiente tamaño]. Los tiempos de cada escenario varían, aunque las comparaciones coincidan. En el arreglo ordenado hay cero intercambios y en el invertido hay un intercambio por cada par que se coloca. Mi conclusión es que Selection Sort sirve para entradas pequeñas o cuando interesa limitar los intercambios. Su costo cuadrático se nota al crecer la entrada».
