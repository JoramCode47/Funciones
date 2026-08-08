
/*
 ======================================================================
 ********************** Declaracion de Funciones **********************
 ======================================================================
 */


// Ejemplo 1: Funciones Simples

string ObtenerNombre()
{
    return "Eduardo Joel Ramírez";
}

var nombre2 = ObtenerNombre();

Console.WriteLine("Nombre 1: " + ObtenerNombre());
Console.WriteLine($"Nombre 2: {nombre2}");

// Ejemplo 2: Funciones que no retornan valor 

void ImprimirFechaYHoraActual()
{
    var fechaYHoraActual = DateTime.Now;
    var mensajeSalida = $"Hoy es {fechaYHoraActual.ToString("yyyy-MM-dd hh:MM:ss")}";

    Console.WriteLine(mensajeSalida);
}

ImprimirFechaYHoraActual();

Console.WriteLine();

// Ejemplo 3: Funciones que reciben parámetro

int Duplicar(int valor)
{
    return valor * 2;
}

var dobleDe5 = Duplicar(5);

Console.WriteLine(dobleDe5); // 10
Console.WriteLine();

int Suma(int sumando1, int sumando2)
{
    return sumando1 + sumando2;
}

var resultadoSuma = Suma(5, 4);

Console.WriteLine(resultadoSuma); // 9
Console.WriteLine();


//Ejemplo 3: Orden de los parámetros

void RepetirEnConsola(string mensaje, int veces)
{
    for (int i = 0; i < veces; i++)
    {
        Console.WriteLine(mensaje + " " + (i + 1));
    }
}

RepetirEnConsola("Este es el mensaje", 4);

Console.WriteLine();


RepetirEnConsola(veces: 7, mensaje: "ESTE ES EL MENSAJE CON PARAMETROS NOMBRADOS");

Console.WriteLine();


// Ejemplo 4: Imprimiendo Matrices

void ImprimirMatriz(int[,] matriz)
{
    for (int fila = 0; fila < matriz.GetLength(0); fila++)
    {
        Console.Write("[ ");
        for (int columna = 0; columna < matriz.GetLength(1); columna++)
        {
            string espacioOComa = matriz.GetLength(1) == (columna + 1) ? " " : ",";
            Console.Write($"{matriz[fila, columna]}" + espacioOComa);
        }
        Console.Write("]");
        Console.WriteLine();
    }
}

int[,] matriz1 = new int[,]
{
    { 5, 7 },
    { 2, 9 },
    { 11, 23 },
};

ImprimirMatriz(matriz1);

Console.WriteLine();


// Ejemplo 5: Funciones con parámetros opcionales

// Los parámetros opcionales deben ir al final de la lista de parámetros, y se les puede asignar un valor por defecto.

void ImprimirEnConsola(string mensaje, bool enMayusculas = true)
{
    if (enMayusculas)
    {
        mensaje = mensaje.ToUpper();
    }
    Console.WriteLine(mensaje);
}


var nombre = "Eduaro Joel";

ImprimirEnConsola(nombre); // "EDUARO JOEL"
ImprimirEnConsola(nombre, true); // "EDUARO JOEL"
ImprimirEnConsola(nombre, false); // "Eduaro Joel"
Console.WriteLine();

// Ejemplo 6: Usando Constantes para el valor de un parámetro opcional

const bool EN_MAYUSCULAS = true;

void ImprimirEnConsola2(string mensaje, bool enMayusculas = EN_MAYUSCULAS)
{
    if (enMayusculas)
    {
        mensaje = mensaje.ToUpper();
    }
    Console.WriteLine(mensaje);
}

ImprimirEnConsola2("Mensaje a Imprimir en consola!!");


// Ejemplo 7: Usando default para el valor de un parámetro opcional

// El valor por defecto ahora es false ya que el valor por defecto de un boolean es false o por ejemplo si fuese un int el valor por defecto es 0
void ImprimirEnConsola3(string mensaje, bool enMayusculas = default)
{
    if (enMayusculas)
    {
        mensaje = mensaje.ToUpper();
    }
    Console.WriteLine(mensaje);
}


ImprimirEnConsola3("Este es el mensaje en consola de nuevo!");
Console.WriteLine();


// Ejemplo 8: Pasando un arreglo normal


double Promedio(int[] numeros)
{
    var suma = 0.0;
    foreach (var numero in numeros)
    {
        suma += numero;
    }
    return suma / numeros.Length;
}


var promedio1 = Promedio(new int[] { 1, 5, 7, 4 });
Console.WriteLine($"Promedio 1: {promedio1}");


// Pasando un arreglo usando params

// al usar params al igual que los parametros opcionales debe de recibir estos
// argumentos al final de la lista de parámetros,
// y se le puede asignar un valor por defecto.
double Promedio2(params int[] numeros)
{
    var suma = 0.0;
    foreach (var numero in numeros)
    {
        suma += numero;
    }
    return suma / numeros.Length;
}

var promedio2 = Promedio2(1, 2, 3, 4, 7, 98);
Console.WriteLine($"Promedio 2: {promedio2}");
Console.WriteLine();


// Pasando Tipos de Referencia a Funciones

// Ejemplo1 : Usando ref para tipos de valor

int cantidad = 5;

void DuplicarFun(int n)
{
    n *= 2;
    Console.WriteLine($"El valor dentro de la función es: {n}");
}

Console.WriteLine($"El valor fuera de la función es: {cantidad}");
DuplicarFun(cantidad);
Console.WriteLine($"El valor fuera de la función es: {cantidad}");


// en caso de que si queramos que se actualice el valor de la variable cantidad podemos usar ref para que se haga la referencia a 
// la variable original la que esta fuera de la función y no la copia
Console.WriteLine();

void DuplicarFun2(ref int n)
{
    n *= 2;
    Console.WriteLine($"El valor dentro de la función usando ref es: {n}");
}

Console.WriteLine($"El valor fuera de la función usando ref es: {cantidad}");
DuplicarFun2(ref cantidad);
Console.WriteLine($"El valor fuera de la función usando ref es: {cantidad}");

// Ejemplo 2: Tipos de referencia

var numeros = new int[] { 1, 2, 3, 4 };

void DuplicarArreglo(int[] numeros)
{
    for (int i = 0; i < numeros.Length; i++)
    {
        numeros[i] *= 2;
    }
}


void ImprimirArreglo(int[] numeros)
{
    foreach (var numero in numeros)
    {
        Console.Write($"{numero} ");
    }
}

Console.WriteLine("Valores del arreglo antes de la duplicación");
ImprimirArreglo(numeros); // 1 2 3 4
DuplicarArreglo(numeros);
Console.WriteLine();
Console.WriteLine("Valores del arreglo despues de la duplicación");
ImprimirArreglo(numeros); // 2 4 6 8
Console.WriteLine();

// Como se observa al pasar un arreglo a una función, se pasa la referencia del arreglo y no una copia de este por lo que muta directamente el arreglo "numeros"
// ya que este tipo de referencia el array si es mutable
// a diferencia que cuando pasamos un tipo de valor a una función si queremos que se modifique se utiliza ref para marcar la referencia de la variable
// pero para los strings que son una tipo de referencia si es un poco especial para este caso
Console.WriteLine();

// Ejemplo 3: Y los strings
nombre = "Eduaro Joel Ramírez";
void PonerEnMayusculas(string nombre)
{
    nombre = nombre.ToUpper();
    Console.WriteLine($"El valor dentro de la función es {nombre}");
}

Console.WriteLine($"El valor antes de la función es {nombre}");
PonerEnMayusculas(nombre);
Console.WriteLine($"El valor despues de la función es {nombre}");
// Como se puede ver a pesar de que string es un tipo de referencia no se muta el string original
// como si pasaramos una array que si lo muta por eso es un caso especial en los strings

// Parámetros out
// Ejemplo 1: un out

int cantidad1;

void DuplicarCantidad(int operando, out int n)
{
    operando *= 2;
    //n *= 2; // n = n * 2 pero no hay un valor para n
    n = operando;
    Console.WriteLine($"El valor dentro de la función es: {n}"); // 8
}


// cantidad1 es la variable de salida ademas que no esta inicializada pero si debe estar declarada
// y al final el 4 que le pasamos como parametro la función trata este argumento como el valor que queremos duplicar
DuplicarCantidad(4, out cantidad1);
Console.WriteLine($"El valor fuera de la función es: {cantidad1}"); // 8

string fechaCadena = DateTime.Today.ToString("dd-MM-yyyy");
DateTime fecha;
bool sePuedeParsear = DateTime.TryParse("2026/06/02", out fecha);
if (sePuedeParsear)
    fechaCadena = fecha.ToString("dd-MM-yyyy");

Console.WriteLine(fechaCadena);
// En concreto con ref lo usamos para mutar una referencia de una variable ya inicializada pero al 
// usar out es si no tenemos una variable inicializada pero si declarada
// recordando que no se retorna esta la variable calro que puede retornar algo como la funcion de ejemplo TryParse de DateTime
// que al final lo que retorna es un booleano pero la variable de salida (out) es la que se modifica o se establece esa referencia

Console.WriteLine();
int resultadoDuplo, resultadoTriplo;

void DuplicarYTriplicar(int operando, out int resultadoDuplo, out int resultadoTriplo)
{
    // es importante que las variables de salida si contenga un valor para su salida
    // en caso contrario nos marcara un error un ejemplo de lo que se utiliza es inicializarlo al inicio del método
    resultadoDuplo = 0;
    resultadoTriplo = 0;

    resultadoDuplo = operando * 2;
    resultadoTriplo = operando * 3;
}

DuplicarYTriplicar(23, out resultadoDuplo, out resultadoTriplo);

Console.WriteLine($"El duplo es: {resultadoDuplo}");
Console.WriteLine($"El triplo es: {resultadoTriplo}");
Console.WriteLine();

int num1;
string numeroString = "Joel";

if(int.TryParse(numeroString, out num1))
{
    Console.WriteLine($"El número es: {num1}");
}
else
{
    Console.WriteLine("Formato incorrecto");
}
Console.WriteLine();

numeroString = "27";

if (int.TryParse(numeroString, out num1))
{
    Console.WriteLine($"El número es: {num1}");
}
else
{
    Console.WriteLine("Formato incorrecto");
}
Console.WriteLine();





// Ejemplo 1: Una simple tupla

// conjunto de valores quepodemos almacenar a una variable parecido a los arrays
// las tuplas nos permiten tener distintos tipos de datos almacenados en una variable


var tupla = (99, 47, "Eduardo");
Console.WriteLine();
Console.WriteLine(tupla); // (99, 47, Eduardo)

Console.WriteLine(tupla.Item1);  // 99
Console.WriteLine(tupla.Item2);  // 47
Console.WriteLine(tupla.Item3);  // Eduardo

// podemos ponerle etiquetas o es como una destructuración si se viene de JavaScript
//(int edadJoel, int edadCristiano, string apellidoUnoJoel) tupla1 = (28, 41, "Ramírez");
(int edadJoel, int edadCristiano, string apellidoUnoJoel) = (28, 41, "Ramírez");
Console.WriteLine();
Console.WriteLine(edadJoel);
Console.WriteLine(edadCristiano);
Console.WriteLine(apellidoUnoJoel);

// Ejemplo 2: Devolviendo varios valores de una función

// Aqui decimos que es una declaracion de función la cual devuelve una tupla de dos elementos de tipo de dato int cada uno (int duplo, int triplo)
// Posteriormente el nombre de la Función y el valor que recibe como parametro DuplicarYTriplicarValor(int valor)
(int duplo, int triplo) DuplicarYTriplicarValor(int valor)
{
    //var duplo = valor * 2;
    //var triplo = valor * 3;
    //var tuplaResultado = (duplo, triplo);
    //return tuplaResultado;

    return (valor * 2, valor * 3);
}

var cantidadDYT = 12;
//(int duplo, int triplo) = DuplicarYTriplicarValor(cantidadDYT);

//Console.WriteLine(duplo);
//Console.WriteLine(triplo);

var resultadoDYT = DuplicarYTriplicarValor(cantidadDYT);

Console.WriteLine();
Console.WriteLine($" su duplo de {cantidadDYT} es {resultadoDYT.duplo}");
Console.WriteLine($" su triplo de {cantidadDYT} es {resultadoDYT.triplo}");
Console.WriteLine();




// Funciones Locales
// llamar a una función dentro de otra función
void SumarEImprimir()
{
    var cantidad = 5;
    ImprimirValor();
    cantidad++;
    ImprimirValor();

    void ImprimirValor()
    {
        Console.WriteLine($"El valor es : {cantidad}");
    }


}

SumarEImprimir();

Console.WriteLine();



// Expresiones Lambda

//int Sumar(int a, int b)
//{
//    return a + b;
//}

int Sumar(int a, int b) => a + b;

var sumar1 = Sumar(7, 4);
Console.WriteLine($"El resultado de la suma es: {sumar1}");


// Action
// Ejemplo 1: Función void que no recibe parámetros

// Un Action es un tipo de dato que representa una función que no retorna nada (void)

Action imprimirMensaje;

void ImprimirFechaYHora()
{
    Console.WriteLine(DateTime.Now.ToString());
}

void ImprimirMiNombre()
{
    Console.WriteLine("Eduardo Joel");
}

// con el tipo de dato action en las variables que se crean de este tipo podemos almacenar no la ejecucion de la 
// función como si se realizara así: ImprimirFechaYHora() por que de esta <= manera lo que se hace es ejecutar la función
//y que se almacene en la variable el resultado
//pero de esta manera ⬇️ solo almacenamos la referencia de esta Función en la variable imprimirMensaje de tipo Action
imprimirMensaje = ImprimirFechaYHora;
imprimirMensaje(); 

imprimirMensaje = ImprimirMiNombre;
imprimirMensaje(); // Eduardo Joel

void ProcesarAction(Action action)
{
    Console.WriteLine("Antes de ejecutar el Action");
    // Ejecuta la funcion que se le pase como argumento Action
    action();
    Console.WriteLine("Despues de ejecutar el Action");
}

//ProcesarAction(imprimirMensaje); // ✅ 
ProcesarAction(ImprimirFechaYHora); // ✅

// Ejercicio 2: Función void que recibe un parámetro

// requiero un Action que represnte una funcion que recibe un entero

Action<int> alterarNumero;

void Sumar1(int valor)
{
    valor++;
    Console.WriteLine($"El valor + 1 es {valor}");
}

alterarNumero = Sumar1;

Console.WriteLine();

// Cualquier funcion que guarde en este ejemplo en alterarNumero debe de ser void porque se utiliza Action que solo es para void,
// y que reciba un parametro <int>

// Ejemplo 3: Función void que recibe 2 parámetros

Action<string, int> imprimirNVeces;

void Imprimir(string mensaje, int veces)
{
    for (int i = 0; i < veces; i++)
    {
        Console.WriteLine(mensaje);
    }
}



imprimirNVeces = Imprimir;

imprimirNVeces("Joram", 4);

Console.WriteLine();

// Func

// Ejemplo 1: Función que retorna un string pero que no recibe parámetros
// A diferencia de Action en Func<es el tipo de dato que retorna> y en Action<el tipo de dato que recibe como parametro> 
Func<string> retornaString;

string ObtenerFechaYHoraActual()
{
    return DateTime.Now.ToString("yyy-MM-dd hh:mm:ss");
}

retornaString = ObtenerFechaYHoraActual;

var resultadoRetornaString = retornaString();
Console.WriteLine(resultadoRetornaString);
Console.WriteLine();


void ProcesarFunc(Func<string> productorDeValor)
{
    Console.WriteLine("Línea anterior");
    var valor = productorDeValor();
    Console.WriteLine("El valor es: " + valor);
    Console.WriteLine("Linea posterior");
}

ProcesarFunc(ObtenerFechaYHoraActual);
Console.WriteLine();
ProcesarFunc(retornaString);
Console.WriteLine();

// Ejemplo 2: Func que recibe parámetros
// los primeros parámetros que le pasen al Func son los parametros de entrada es decir los argumentos que utiliza la función
// pero el ultimo tipo de dato que ingrese es el tipo de dato que retorna

Func<int, string> recibeEnteroRerotnaString;

string ObtenerNombreDelMes(int mes)
{
    var fecha = new DateTime(2026, mes, 1);
    return fecha.ToString("MMMM");
}

recibeEnteroRerotnaString = ObtenerNombreDelMes;
var resultadoRecibeEnteroRetornaString = recibeEnteroRerotnaString(4);

Console.WriteLine(resultadoRecibeEnteroRetornaString);
Console.WriteLine();


// Predicados

// Un Predicado es un Func que siempre retorna un booleano

bool EsPar(int n)
{
    return n % 2 == 0;
}


Predicate<int> predicado = EsPar;

var numero4 = 4;

Console.WriteLine($"¿Es {numero4} par? {predicado(numero4)}");

numero4 = 5;

Console.WriteLine($"¿Es {numero4} par? {predicado(numero4)}");
Console.WriteLine();


// Delegados

// Cada uno de estos son ejemplos de delegados
// Un Delegado es un puntero que apunta a una función y almacena la referencia de dicha función
Action action;
Func<int, string, string, double, string> func;
Predicate<int> predicate;

bool TryParse2(string valor, out int resultado)
{
    return int.TryParse(valor, out resultado);
}

// no se puede utilizar Func para guardar una referencia de una función que recibe parametros out
//Func<string, out int, bool> tryParseFunc = TryParse2; // ❌

// =================== Descomentar abajo =====================

//TryParseDelegado miTryParse = TryParse2;

//int cantidadDelegadoOut;

//if(miTryParse("23", out cantidadDelegadoOut))
//{
//    Console.WriteLine(cantidadDelegadoOut);
//}

//delegate bool TryParseDelegado(string valor, out int resultado);

// =================== Descomentar arriba =====================
Console.WriteLine();

// Funciones Anónimas

// Ejemplo 1: una simple función anónima

// es una funcionalidad sin nombre como cuando queremos usar una función y pasarle parametros pero no nos interesa
// declararla es decir darle nombre a la función

Action imprimirMensaje2 = () =>
{
    Console.WriteLine(DateTime.Now.ToString());
};

imprimirMensaje2();
Console.WriteLine();

// Ejemplo 2: Pasando una función anónima como parámetro

void ProcesarFuncionAnonima(Action accion)
{
    Console.WriteLine("Antes de ejecutar la acción");
    accion();
    Console.WriteLine("Despues de ejecutar la acción");
}

ProcesarFuncionAnonima(() =>
{
    Console.WriteLine(DateTime.Now.ToString());
});

Console.WriteLine();

// Ejemplo 3: Función anónimaque recibe un parámetro y retorna un valor

//Func<int, int> duplicar = (int a) => a * 2; ✅
// es importante mencionar que si es de una sola linea la función ya lleva el return implicito en el cuerpo de la función 
// ademas que se puede evitar los parentesis si es un solo parametro ademas de el tipo de dato que recibe como parámetro
// ya que viene implicito en la declaracion de Func<int(recibe entero), int(retorna entero)>
Func<int, int> duplicar = a => a * 2;

// Ejemplo 4: Función anónima que reciba 2 parámetros y retorna un valor
// al tener más de un parametro no esta permitido no usar parentesis en los parametros como en el caso anterior
//Func<bool, string, int> ejemplo1 = (bool bool1, string string1) =>
Func<bool, string, int> ejemplo1 = (bool1, string1) =>
{
    return 27;
};

// Función Main

// Debido a que trabajamos con sentencias de alto nivel ya no es tan habitual que se vea la función Main
// esta es la funcón que se ejecuta al correr una app de C#, es el punto de entrada a nuestro software

Console.WriteLine($"Recibiendo {args.Length} argumentos de la consola");

foreach(var arg in args)
{
    Console.WriteLine(arg);
}

// Nuestra app puede recibir argumentos aun que no se muestre la funcion Main es como si estuvuera presente

// En la ruta donde se encuentra el archivo exe de nuestra app 
// bin\Debug\net10.0
// .\Funciones.exe 23 98 47 Eduardo Joel

// Imprimira 
/*
 
Recibiendo 5 argumentos de la consola
23
98
47
Eduardo
Joel
 */


Console.ReadKey();