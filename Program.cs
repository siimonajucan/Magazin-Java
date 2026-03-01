using System;

class Program
{
    static void Main()
    {
        // Citim numarul de ore lucrate (int)
        Console.Write("Introduceti numarul de ore lucrate: ");
        int oreLucrate = Convert.ToInt32(Console.ReadLine());

        // Citim tariful pe ora (double)
        Console.Write("Introduceti tariful pe ora: ");
        double tarifPeOra = Convert.ToDouble(Console.ReadLine());

        // Calculam salariul
        double salariu = oreLucrate * tarifPeOra;

        // Afisam salariul
        Console.WriteLine("Salariul este: " + salariu + " lei");

        // Verificam salariul
        if (salariu > 3000)
        {
            Console.WriteLine("Salariu mare");
        }
        else
        {
            Console.WriteLine("Ati lucrat prea putine ore pentru a avea un salariu mare!");
        }
    }
}