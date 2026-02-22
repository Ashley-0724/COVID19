using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // ===============================
        // 1. Crear universo de 500 ciudadanos
        // ===============================
        HashSet<string> ciudadanos = new HashSet<string>();

        for (int i = 1; i <= 500; i++)
        {
            ciudadanos.Add("Ciudadano " + i);
        }

        // ===============================
        // 2. Crear conjunto Pfizer (75)
        // ===============================
        HashSet<string> pfizer = new HashSet<string>();

        for (int i = 1; i <= 75; i++)
        {
            pfizer.Add("Ciudadano " + i);
        }

        // ===============================
        // 3. Crear conjunto AstraZeneca (75)
        // ===============================
        HashSet<string> astraZeneca = new HashSet<string>();

        for (int i = 50; i <= 124; i++)
        {
            astraZeneca.Add("Ciudadano " + i);
        }

        // ===============================
        // OPERACIONES DE TEORÍA DE CONJUNTOS
        // ===============================

        // Unión (vacunados con al menos una dosis)
        var vacunados = pfizer.Union(astraZeneca);

        // No vacunados: U - (P ∪ A)
        var noVacunados = ciudadanos.Except(vacunados);

        // Ambas dosis: P ∩ A
        var ambasDosis = pfizer.Intersect(astraZeneca);

        // Solo Pfizer: P - A
        var soloPfizer = pfizer.Except(astraZeneca);

        // Solo AstraZeneca: A - P
        var soloAstra = astraZeneca.Except(pfizer);

        // ===============================
        // MOSTRAR RESULTADOS
        // ===============================

        Console.WriteLine("Ciudadanos no vacunados: " + noVacunados.Count());
        Console.WriteLine("Ciudadanos con ambas dosis: " + ambasDosis.Count());
        Console.WriteLine("Ciudadanos solo Pfizer: " + soloPfizer.Count());
        Console.WriteLine("Ciudadanos solo AstraZeneca: " + soloAstra.Count());

        Console.ReadLine();
    }
}