using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarefas;

public static class Atividade1
{
    private static int AcharMenor(int numero1, int numero2, int numero3)
    {
        int menor = numero1;
        int medio = numero2;
        int maior = numero3;

        // achar o menor
        if (menor > medio)
        {
            menor = medio;
        }
        else if (maior < menor)
        {
            menor = maior;
        }

        return menor;
    }

    private static int AcharMaior(int numero1, int numero2, int numero3)
    {
        int menor = numero1;
        int medio = numero2;
        int maior = numero3;

        if (menor > maior)
        {
            maior = menor;
        }
        else if (medio > maior)
        {
            maior = medio;
        }

        return maior;
    }

    private static int AcharMedio(int numero1, int numero2, int numero3)
    {
        int menor = numero1;
        int medio = numero2;
        int maior = numero3;

        if (menor > medio && medio < maior) // se o menor valor for menor que o valor médio e menor que o maior valor
        {
            // porque então o valor de "menor" seria maior que médio
            medio = menor;
        } else if (menor < medio && maior < medio)
        {
            medio = maior;
        }
        
        return medio;
    }

    private static string OrdernarNumeros(int numero1, int numero2, int numero3)
    {
        int menor = AcharMenor(numero1, numero2, numero3);
        int medio = AcharMedio(numero1, numero2, numero3);
        int maior = AcharMaior(numero1, numero2, numero3);

        return $"menor é {menor}, medio é {medio}, maior é {maior}";
    }

    public static void Run()
    {
        int numero1 = 40;
        int numero2 = 11;
        int numero3 = 6;

        Console.WriteLine(OrdernarNumeros(numero1, numero2, numero3));


    }
}
