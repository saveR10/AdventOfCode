using AOC;
using AOC.DataStructures.Clustering;
using AOC.Model;
using AOC.SearchAlghoritmhs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using static AOC.SearchAlghoritmhs.ResearchAlgorithmsAttribute;

namespace AOC2026
{
    [ResearchAlgorithms(
        title: "Day 8: Word Pass",
        TypologyEnum.TextRules | //La sequenza viene generata applicando regole sui caratteri.
        TypologyEnum.Trolling, //La dimensione apparente della sequenza è fuori scala.
        ResolutionEnum.Reduction | // Riduciamo la generazione completa a un problema di ricerca di un singolo indice.
        ResolutionEnum.NumberTheory, //Utilizziamo la progressione dei numeri triangolari per determinare lo step.
        DifficultEnum.Medium, "Generazione incrementale e ricostruzione inversa indicizzata" //La difficoltà sta nell'intuizione matematica, non nell'implementazione.
    )]
    /// <summary>
    /// Ricostruisce il carattere presente in una determinata posizione
    /// della sequenza generata dall'algoritmo di estensione del seed,
    /// senza materializzare l'intera stringa.
    /// 
    /// Individua lo step che contiene l'indice richiesto e percorre
    /// gli step in ordine inverso.
    /// 
    /// Quando l'indice appartiene al blocco aggiunto nello step corrente,
    /// applica la trasformazione inversa della posizione, tenendo conto
    /// dell'inversione dei caratteri effettuata durante la generazione.
    /// 
    /// Continua fino a ricondurre l'indice a una posizione del seed.
    /// </summary>
    /// <param name="seed">Stringa iniziale.</param>
    /// <param name="index">Posizione zero-based da ricostruire.</param>
    /// <returns>Carattere presente nella posizione richiesta.</returns>
    public class Day8 : Solver, IDay
    {

        public void Part1(object input, bool test, ref object solution)
        {
            string inputText = (string)input;

            var lines = inputText.Split(
                Delimiter.delimiter_line,
                StringSplitOptions.RemoveEmptyEntries);

            string seed = lines[0].Split(Delimiter.DoubleDot,StringSplitOptions.RemoveEmptyEntries)[1];
            int passwordStart = int.Parse(lines[1].Split(Delimiter.DoubleDot, StringSplitOptions.RemoveEmptyEntries)[1]);
            int passwordLength = int.Parse(lines[2].Split(Delimiter.DoubleDot, StringSplitOptions.RemoveEmptyEntries)[1]);

            var sb = new StringBuilder(seed);

            int n = 1;
            int targetLength = passwordStart + passwordLength;

            while (sb.Length < targetLength)
            {
                for (int i = n + n - 1; i >= n; i--)
                    sb.Append(sb[i]);

                n++;
            }

            solution = sb.ToString(passwordStart, passwordLength);
        }







        private static char GetChar(string seed, long index)
        {
            long step = 0;
            long length = seed.Length;

            while (length <= index)
            {
                step++;
                length += step;
            }

            while (step > 0)
            {
                long previousLength = length - step;

                if (index >= previousLength)
                {
                    long offset = index - previousLength;
                    index = 2 * step - 2 - offset;
                }

                length = previousLength;
                step--;
            }

            return seed[(int)index];
        }

        public void Part2(object input, bool test, ref object solution)
        {
            string inputText = (string)input;

            var lines = inputText.Split(
                Delimiter.delimiter_line,
                StringSplitOptions.RemoveEmptyEntries);

            string seed = lines[0].Split(
                Delimiter.DoubleDot,
                StringSplitOptions.RemoveEmptyEntries)[1].Trim();

            long passwordStart = long.Parse(lines[1].Split(
                Delimiter.DoubleDot,
                StringSplitOptions.RemoveEmptyEntries)[1]);

            int passwordLength = int.Parse(lines[2].Split(
                Delimiter.DoubleDot,
                StringSplitOptions.RemoveEmptyEntries)[1]);

            passwordStart += 100_000_000_000_000L;

            var password = new StringBuilder(passwordLength);

            for (int i = 0; i < passwordLength; i++)
            {
                password.Append(GetChar(seed, passwordStart - 1 + i));
            }

            solution = password.ToString();
        }
        //bpwrgkbpwdqrggdb
        //pkwrgbpkdbwrgrbp
        //pwrgkbpwdqrggdbp
    }
}
