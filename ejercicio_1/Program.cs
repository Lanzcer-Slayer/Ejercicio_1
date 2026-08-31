// --------------------------------------------------------------------
// ENCABEZADO DEL PROGRAMA

// Muestra en la consola el nombre o número del ejercicio.
Console.WriteLine("EJERCICIO_1");

// Muestra el título que describe lo que realiza el programa.
Console.WriteLine("CÁLCULO DEL PROMEDIO DE TRES CALIFICACIONES");

// Deja una línea en blanco para separar visualmente el encabezado.
Console.WriteLine();

// --------------------------------------------------------------------
// ENTRADAS DE DATOS

// Muestra un mensaje pidiendo al usuario que ingrese la primera calificación.
// Write se utiliza para escribir el mensaje sin hacer un salto de línea.
Console.Write("Ingrese la primera calificación: ");

// Lee lo que el usuario escribe en la consola.
// Console.ReadLine() obtiene el dato como texto.
// Convert.ToDouble() convierte ese texto a un número decimal.
// El valor se guarda en la variable llamada calificacion1.
double calificacion1 = Convert.ToDouble(Console.ReadLine());


// Muestra un mensaje solicitando la segunda calificación.
Console.Write("Ingrese la segunda calificación: ");

// Lee la segunda calificación, la convierte a tipo double
// y la guarda en la variable calificacion2.
double calificacion2 = Convert.ToDouble(Console.ReadLine());


// Muestra un mensaje solicitando la tercera calificación.
Console.Write("Ingrese la tercera calificación: ");

// Lee la tercera calificación, la convierte a tipo double
// y la guarda en la variable calificacion3.
double calificacion3 = Convert.ToDouble(Console.ReadLine());


// --------------------------------------------------------------------
// OPERACIONES

// Suma las tres calificaciones y divide el resultado entre 3.
// El resultado final se guarda en la variable llamada promedio.
// Se utiliza 3.0 para indicar que la división se realiza con números decimales.
double promedio = (calificacion1 + calificacion2 + calificacion3) / 3.0;


// --------------------------------------------------------------------
// SALIDAS DE DATOS

// Deja una línea en blanco antes de mostrar el resultado.
Console.WriteLine();

// Muestra el promedio calculado.
// El signo $ permite insertar variables dentro del texto usando { }.
// La variable promedio contiene el resultado.
// :F2 indica que el resultado se mostrará con 2 decimales.
Console.WriteLine($"El promedio de las tres calificaciones es: {promedio:F2}");