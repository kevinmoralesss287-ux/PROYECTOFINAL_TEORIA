using System;

namespace AutomataPilaPalindromos
{
    class TestRunner
    {
        static void Main()
        {
            Console.WriteLine("Iniciando pruebas automaticas de SimuladorAutomataPila...");

            string[] acceptedCases = new string[] { "", "ε", "aa", "bb", "abba", "baab", "aabbaa", "ababbaba", "bbaabb", "aaaabbbbbaaaabbbbbaaaa" };
            string[] rejectedCases = new string[] { "a", "b", "aba", "bab", "ab", "ba", "abbb", "aabb", "bbaa", "aab", "abc", "101", "a b" };

            int passed = 0;
            int total = acceptedCases.Length + rejectedCases.Length;

            Console.WriteLine("\n--- CASOS QUE DEBEN SER ACEPTADOS ---");
            foreach (var test in acceptedCases)
            {
                var res = AutomataSimulator.Simulate(test);
                bool ok = res.IsAccepted;
                Console.WriteLine(string.Format("Input: \"{0}\" -> Result: {1} (Pasos: {2}) | {3}", test, res.FinalMessage, res.Steps.Count, ok ? "PASS" : "FAIL"));
                if (ok) passed++;
            }

            Console.WriteLine("\n--- CASOS QUE DEBEN SER RECHAZADOS ---");
            foreach (var test in rejectedCases)
            {
                var res = AutomataSimulator.Simulate(test);
                bool ok = !res.IsAccepted;
                Console.WriteLine(string.Format("Input: \"{0}\" -> Result: {1} (Pasos: {2}) | {3}", test, res.FinalMessage, res.Steps.Count, ok ? "PASS" : "FAIL"));
                if (ok) passed++;
            }

            Console.WriteLine(string.Format("\nRESUMEN DE PRUEBAS: {0}/{1} pasadas.", passed, total));
            if (passed == total)
            {
                Console.WriteLine("TODAS LAS PRUEBAS PASARON SATISFACTORIAMENTE!");
            }
        }
    }
}
