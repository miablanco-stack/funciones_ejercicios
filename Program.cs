 // tarea 1 : ejercicios del 1 al 5
// 6. Validar edad
static bool ValidarEdad(int edad)
{
    return edad >= 18;
}

// 7. Potencias usando Math.Pow
static double CalcularPotencia(double numero, double exponente)
{
    return Math.Pow(numero, exponente);
}

// 8. Convertir cadenas
static string ConvertirMayusculas(string texto)
{
    return texto.ToUpper();
}

static string ConvertirMinusculas(string texto)
{
    return texto.ToLower();
}

// 9. Calcular promedio estudiantil
static double CalcularPromedio(double n1, double n2, double n3)
{
    return (n1 + n2 + n3) / 3;
}

// 10. Validar entradas con TryParse
static void ValidarNumero(string texto)
{
    int numero;

    if (int.TryParse(texto, out numero))
    {
        Console.WriteLine("Numero valido: " + numero);
    }
    else
    {
        Console.WriteLine("Entrada invalida");
    }
} 

