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
using System.Text.RegularExpressions;
using static AOC.SearchAlghoritmhs.ResearchAlgorithmsAttribute;

namespace AOC2026
{
    [ResearchAlgorithms(
        title: "Day 5: Rhythmic Factory",
        TypologyEnum.MachineInstructions, // simulazione di una macchina che esegue istruzioni modificando il proprio stato.
        ResolutionEnum.BFS, //esplorazione dello spazio degli stati mediante ricerca in ampiezza.
        DifficultEnum.Hard, //soprattutto per Part 2, dove bisogna capire come rendere finita un'esplorazione teoricamente illimitata sfruttando il limite del display.
        "Simulazione di una macchina virtuale (calcolatrice) dotata di un display numerico "
        + "e di pulsanti che eseguono differenti operazioni sul valore visualizzato. "
        + "Le istruzioni disponibili comprendono: concatenazione di cifre, moltiplicazione, "
        + "divisione intera, sostituzione di cifre, conversione ottale e cancellazione "
        + "dell'ultima cifra (backspace). "
        + "Part 1: esplorazione degli stati raggiungibili partendo da zero, limitando "
        + "la profondità di ricerca a tre pressioni. Si utilizza BFS con Queue e HashSet "
        + "per evitare di elaborare più volte lo stesso valore. Il risultato è la somma "
        + "di tutti i valori distinti raggiungibili. "
        + "Part 2: esplorazione completa dello spazio degli stati raggiungibili, senza "
        + "limite al numero di pressioni. Il display può contenere esclusivamente valori "
        + "compresi tra 0 e 9999, rendendo finito lo spazio di ricerca. La BFS continua "
        + "fino all'esaurimento della coda, individuando tutti gli stati raggiungibili. "
        + "Anche in questo caso si utilizza HashSet per evitare cicli e duplicazioni."
    )]

    public class Day5 : Solver, IDay
    {
        public class MachineState
        {
            public BigInteger Value { get; set; }
            public int PressCount { get; set; }
        }

        public void Part1(object input, bool test, ref object solution)
        {
            string inputText = ((string)input);

            var instructions = inputText
                .Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
                .Select(i => i.Trim('[', ']', '\r', '\n'))
                .ToList();
            var digits = instructions
                .Where(i => BigInteger.TryParse(i, out _))
                .Select(BigInteger.Parse)
                .ToList();

            var operations = instructions
                .Where(i => !BigInteger.TryParse(i, out _))
                .ToList();

            var visited = new HashSet<BigInteger>();
            var queue = new Queue<MachineState>();

            visited.Add(BigInteger.Zero);

            queue.Enqueue(new MachineState
            {
                Value = BigInteger.Zero,
                PressCount = 0
            });

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (current.PressCount >= 3)
                    continue;

                foreach (var digit in digits)
                {
                    string value = current.Value == 0 ? "" : current.Value.ToString();
                    BigInteger newValue = BigInteger.Parse(value + digit);
                    AddState(newValue, current.PressCount + 1);
                }

                foreach (var operation in operations)
                {
                    BigInteger newValue = current.Value;

                    if (operation.StartsWith("*"))
                    {
                        newValue *= BigInteger.Parse(operation.Substring(1));
                    }
                    else if (operation.StartsWith("/"))
                    {
                        newValue /= BigInteger.Parse(operation.Substring(1));
                    }
                    else if (operation.Contains("->"))
                    {
                        var parts = operation.Split(new[] { "->" },
                            StringSplitOptions.None);

                        string replaced = current.Value.ToString()
                            .Replace(parts[0], parts[1]);

                        newValue = BigInteger.Parse(replaced);
                    }
                    else if (operation == "oct")
                    {
                        newValue = BigInteger.Parse(ToOctal(current.Value));
                    }
                    else if (operation == "bksp")
                    {
                        newValue /= 10;
                    }

                    AddState(newValue, current.PressCount + 1);
                }
            }

            solution = visited.Aggregate(BigInteger.Zero, (sum, value) => sum + value);

            void AddState(BigInteger value, int pressCount)
            {
                if (visited.Add(value))
                {
                    queue.Enqueue(new MachineState
                    {
                        Value = value,
                        PressCount = pressCount
                    });
                }
            }
            string ToOctal(BigInteger value)
            {
                if (value == 0) return "0";

                string result = "";

                while (value > 0)
                {
                    result = (value % 8).ToString() + result;
                    value /= 8;
                }

                return result;
            }
        }
        public void Part2(object input, bool test, ref object solution)
        {
            string inputText = (string)input;

            var instructions = inputText
                .Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
                .Select(i => i.Trim('[', ']', '\r', '\n'))
                .ToList();

            var digits = instructions
                .Where(i => BigInteger.TryParse(i, out _))
                .Select(BigInteger.Parse)
                .ToList();

            var operations = instructions
                .Where(i => !BigInteger.TryParse(i, out _))
                .ToList();

            var visited = new HashSet<BigInteger>();
            var queue = new Queue<BigInteger>();

            visited.Add(BigInteger.Zero);
            queue.Enqueue(BigInteger.Zero);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                // Premi numerici
                foreach (var digit in digits)
                {
                    string value = current == 0 ? "" : current.ToString();
                    BigInteger newValue = BigInteger.Parse(value + digit);

                    AddState(newValue);
                }

                // Operazioni
                foreach (var operation in operations)
                {
                    BigInteger newValue = current;

                    if (operation.StartsWith("*"))
                    {
                        newValue *= BigInteger.Parse(operation.Substring(1));
                    }
                    else if (operation.StartsWith("/"))
                    {
                        newValue /= BigInteger.Parse(operation.Substring(1));
                    }
                    else if (operation.Contains("->"))
                    {
                        var parts = operation.Split(
                            new[] { "->" },
                            StringSplitOptions.None);

                        string replaced = current.ToString()
                            .Replace(parts[0], parts[1]);

                        newValue = BigInteger.Parse(replaced);
                    }
                    else if (operation == "oct")
                    {
                        newValue = BigInteger.Parse(ToOctal(current));
                    }
                    else if (operation == "bksp")
                    {
                        newValue /= 10;
                    }

                    AddState(newValue);
                }
            }

            solution = visited.Aggregate(
                BigInteger.Zero,
                (sum, value) => sum + value);

            void AddState(BigInteger value)
            {
                // Il display accetta solo valori da 0 a 9999
                if (value < 0 || value > 9999)
                    return;

                if (visited.Add(value))
                {
                    queue.Enqueue(value);
                }
            }

            string ToOctal(BigInteger value)
            {
                if (value == 0) return "0";

                string result = "";

                while (value > 0)
                {
                    result = (value % 8).ToString() + result;
                    value /= 8;
                }

                return result;
            }
        }


    }
}
