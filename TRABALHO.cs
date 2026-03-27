using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Dictionary<string, (string, double, int)> lista = new Dictionary<string, (string, double, int)>();

    static void Main()
    {
        int op;

        do
        {
            Console.WriteLine("\n1 add");
            Console.WriteLine("2 listar");
            Console.WriteLine("3 buscar");
            Console.WriteLine("4 grupo");
            Console.WriteLine("5 carga total");
            Console.WriteLine("6 mais pesado");
            Console.WriteLine("7 remover");
            Console.WriteLine("0 sair");

            Console.Write("op: ");
            int.TryParse(Console.ReadLine(), out op);

            if (op == 1) add();
            else if (op == 2) listar();
            else if (op == 3) buscar();
            else if (op == 4) grupo();
            else if (op == 5) total();
            else if (op == 6) pesado();
            else if (op == 7) remover();

        } while (op != 0);
    }

    static void add()
    {
        Console.Write("nome: ");
        string n = Console.ReadLine().ToLower();

        if (lista.ContainsKey(n))
        {
            Console.WriteLine("ja tem esse");
            return;
        }

        Console.Write("grupo: ");
        string g = Console.ReadLine();

        Console.Write("carga: ");
        double c;
        if (!double.TryParse(Console.ReadLine(), out c))
        {
            Console.WriteLine("erro");
            return;
        }

        Console.Write("reps: ");
        int r;
        if (!int.TryParse(Console.ReadLine(), out r))
        {
            Console.WriteLine("erro");
            return;
        }

        lista.Add(n, (g, c, r));
        Console.WriteLine("foi");
    }

    static void listar()
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("vazio");
            return;
        }

        foreach (var x in lista)
        {
            Console.WriteLine($"{x.Key} - {x.Value.Item1} - {x.Value.Item2}kg - {x.Value.Item3}");
        }
    }

    static void buscar()
    {
        Console.Write("nome: ");
        string n = Console.ReadLine().ToLower();

        if (!lista.ContainsKey(n))
        {
            Console.WriteLine("nao tem");
            return;
        }

        var x = lista[n];
        Console.WriteLine($"{n} - {x.Item1} - {x.Item2}kg - {x.Item3}");
    }

    static void grupo()
    {
        Console.Write("grupo: ");
        string g = Console.ReadLine().ToLower();

        var res = lista.Where(x => x.Value.Item1.ToLower() == g);

        if (!res.Any())
        {
            Console.WriteLine("nada");
            return;
        }

        foreach (var x in res)
        {
            Console.WriteLine(x.Key);
        }
    }

    static void total()
    {
        double t = lista.Sum(x => x.Value.Item2);
        Console.WriteLine("total: " + t);
    }

    static void pesado()
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("nada");
            return;
        }

        var p = lista.OrderByDescending(x => x.Value.Item2).First();
        Console.WriteLine($"{p.Key} - {p.Value.Item2}kg");
    }

    static void remover()
    {
        Console.Write("nome: ");
        string n = Console.ReadLine().ToLower();

        if (!lista.ContainsKey(n))
        {
            Console.WriteLine("nao achou");
            return;
        }

        lista.Remove(n);
        Console.WriteLine("tirou");
    }
}