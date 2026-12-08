using AOC;
using AOC.DataStructures.Clustering;
using AOC.Model;
using AOC.SearchAlghoritmhs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using static AOC.SearchAlghoritmhs.ResearchAlgorithmsAttribute;

namespace AOC2026
{
    [ResearchAlgorithms(
        title: "Day 4: Perilous Pier",
        TypologyEnum.TextRules, //il problema riguarda stringhe, pattern ripetuti e caratteri wildcard.
        ResolutionEnum.BruteForce, //provi tutte le possibili lunghezze, dalla più piccola alla più grande, fino a trovare quella valida.
        DifficultEnum.Medium, //Part 1 è semplice, mentre Part 2 richiede di capire che bisogna concatenare tutti i barcode e applicare lo stesso algoritmo.
        "Ricerca della sequenza minima di istruzioni necessaria per ricostruire "
        + "un barcode danneggiato. Il barcode è composto da sei possibili colori "
        + "e da caratteri '?' che rappresentano posizioni sconosciute. "
        + "Part 1: per ogni barcode vengono provate sequenze di lunghezza crescente. "
        + "Una sequenza è valida quando tutte le posizioni congruenti modulo la sua "
        + "lunghezza contengono lo stesso colore noto. I caratteri '?' non impongono "
        + "vincoli. Si sommano le lunghezze minime trovate. "
        + "Part 2: applicazione dello stesso principio all'intera concatenazione "
        + "dei barcode, trattandola come un'unica sequenza. "
        + "La verifica utilizza l'indicizzazione modulare e il controllo di "
        + "consistenza dei caratteri nelle rispettive posizioni."
    )]
    public class Day4 : Solver, IDay
    {
        public bool CanPrint(string barcode, int length)
        {
            for (int i = 0; i < barcode.Length; i++)
            {
                if (barcode[i] != '?' &&
                    barcode[i] != barcode[i % length])
                {
                    return false;
                }
            }

            return true;
        }

        public int GetMinimumInstructions(string barcode)
        {
            int n = barcode.Length;

            for (int length = 1; length <= n; length++)
            {
                bool valid = true;

                for (int i = 0; i < length; i++)
                {
                    char required = '?';

                    for (int j = i; j < n; j += length)
                    {
                        if (barcode[j] == '?')
                            continue;

                        if (required == '?')
                            required = barcode[j];
                        else if (required != barcode[j])
                        {
                            valid = false;
                            break;
                        }
                    }

                    if (!valid)
                        break;
                }

                if (valid)
                    return length;
            }

            return n;
        }
        public void Part1(object input, bool test, ref object solution)
        {
            string inputText = (string)input;

            var barcodes = inputText.Split(
                Delimiter.delimiter_line,
                StringSplitOptions.RemoveEmptyEntries);

            int total = 0;

            foreach (string barcode in barcodes)
            {
                int instructions = GetMinimumInstructions(barcode);

                total += instructions;
            }

            solution = total;
        }

        public void Part2(object input, bool test, ref object solution)
        {
            string test2 = @"rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r";

            //input = test2;
            string barcode = ((string)input)
       .Replace("\r", "")
       .Replace("\n", "")
       .Trim();

            int result = GetMinimumInstructionsPart2(barcode);

            solution = result;
        }

        public int GetMinimumInstructionsPart2(string barcode)
        {
            int n = barcode.Length;

            for (int length = 1; length <= n; length++)
            {
                char[] instructions = new char[length];
                bool valid = true;

                for (int i = 0; i < n; i++)
                {
                    char current = barcode[i];

                    // I punti interrogativi possono assumere qualsiasi colore
                    if (current == '?')
                        continue;

                    int position = i % length;

                    if (instructions[position] == '\0')
                    {
                        instructions[position] = current;
                    }
                    else if (instructions[position] != current)
                    {
                        valid = false;
                        break;
                    }
                }

                if (valid)
                    return length;
            }

            return n;
        }

    }
}
