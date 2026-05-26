//ejercicios de entrega 
 
 // tarea 1 : ejercicios del 1 al 5

 // tarea 2 : ejercicios del 6 al 10
 
// 1. Función para calcular área de un triángulo
static double AreaTriangulo(double baseTriangulo, double altura)
{
    return (baseTriangulo * altura) / 2;
}

// 2. Procedimiento para mostrar menú
static void MostrarMenu()
{
    Console.WriteLine("===== MENU =====");
    Console.WriteLine("1. Sumar");
    Console.WriteLine("2. Restar");
    Console.WriteLine("3. Salir");
}

// 3. Función para determinar si un número es par
static bool EsPar(int numero)
{
    return numero % 2 == 0;
}

// 4. Función para calcular salario
static double CalcularSalario(double horas, double pagoHora)
{
    return horas * pagoHora;
}

// 5. Funciones matemáticas
static int Suma(int a, int b)
{
    return a + b;
}

static int Resta(int a, int b)
{
    return a - b;
}

static int Multiplicacion(int a, int b)
{
    return a * b;
}

static double Division(double a, double b)
{
    if (b != 0)
    {
        return a / b;
    }
    else
    {
        Console.WriteLine("No se puede dividir entre cero");
        return 0;
    }
}


