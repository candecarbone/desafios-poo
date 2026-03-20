using System;

class Program
{
    static void Main(string[] args)
    {
        // Llamadas a cada ejercicio
        Desafios.d1();
        Desafios.d2();
        Desafios.d3();
        Desafios.d4();
        Desafios.d5();
        Desafios.d6();
        Desafios.d7();
        Desafios.d8();
        Desafios.d9();
        Desafios.d10();
        Desafios.d11();
    }
}

class Desafios
{
    // Desafio 1
    public static void d1()
    {
        Console.WriteLine("Hello World!");
    }

    // Desafio 2
    public static void d2()
    {
        string text = "Hola desde C#";
        Console.WriteLine(text);
    }

    // Desafio 3
    public static void d3()
    {
        bool on = true;
        Console.WriteLine("Encendido: " + on);
    }

    // Desafio 4
    public static void d4()
    {
        string pi = "3.1416";
        var pi2 = float.Parse(pi);
        Console.WriteLine(pi2);
    }

    // Desafio 5
    public static void d5()
    {
        int number = -5;
        if (number > 0)
        {
            Console.WriteLine("El número es positivo");
        }
        else
        {
            Console.WriteLine("El número es negativo");
        }
    }
    
    // Desafio 6
    public static void d6()
    {
        int number = -5;
        if (number > 0)
        {
            Console.WriteLine("El número es positivo");
        }
        else if (number < 0)
        {
            Console.WriteLine("El numero es negativo");
        }
        else
        {
            Console.WriteLine("El numero es cero");
        }
    }
    
    // Desafio 7
    public static void d7()
    {
        string nombre = "Juan";
        int edad = 30;
        Console.WriteLine("Hola, me llamo " + nombre + " y tengo " + edad);
    }
    
    // Desafio 8
    public static void d8()
    {
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"El valor de i {i}");
        }
    }
    
    // Desafio 9
    public static void d9()
    {
        string text = "Hola mundo";
        Console.WriteLine(text[0]);
        Console.WriteLine(text[text.Length - 1]);
    }
    
    // Desafio 10
    public static void d10()
    {
        List<int> list = new List<int>() { 1, 2, 3 };
        list.Add(4);
        Console.WriteLine(string.Join(",", list));
    }
    
    // Desafio 11
    public static void d11()
    {
        List<int> list = new List<int>() {1, 2, 3, 4};
        foreach (int element in list)
        {
            Console.WriteLine(element);
        }
    }
}