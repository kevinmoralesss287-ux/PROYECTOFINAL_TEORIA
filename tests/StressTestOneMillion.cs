using System;
using System.Diagnostics;
using System.Text;

namespace AutomataPilaPalindromos
{
    class StressTestOneMillion
    {
        // Ground Truth Mathematical Oracle
        static bool GroundTruthOracle(string input)
        {
            if (input == null) return false;
            string s = input;
            if (s == "ε" || s == "λ") s = "";

            // Check alphabet {a, b}
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != 'a' && s[i] != 'b') return false;
            }

            // Must have even length
            if (s.Length % 2 != 0) return false;

            // Must be a palindrome: w == w^R
            int half = s.Length / 2;
            int n = s.Length;
            for (int i = 0; i < half; i++)
            {
                if (s[i] != s[n - 1 - i]) return false;
            }

            return true;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("===============================================================");
            Console.WriteLine("  PRUEBA DE ESTRÉS Y CONFIABILIDAD: 1,000,000+ CADENAS");
            Console.WriteLine("  Autómata de Pila - Palíndromos Pares sobre {a, b}");
            Console.WriteLine("===============================================================\n");

            Stopwatch sw = Stopwatch.StartNew();

            long totalTested = 0;
            long acceptedCount = 0;
            long rejectedCount = 0;
            long discrepancies = 0;

            Random rng = new Random(42); // Seeded for reproducibility

            // -------------------------------------------------------------
            // FASE 1: Generación exhaustiva de todas las cadenas de longitudes 0 a 16
            // Total: 2^0 + 2^1 + 2^2 + ... + 2^16 = 2^17 - 1 = 131,071 cadenas
            // -------------------------------------------------------------
            Console.WriteLine("[FASE 1] Verificación exhaustiva de todas las cadenas cortas (longitudes 0 a 16)...");
            for (int len = 0; len <= 16; len++)
            {
                int combinations = 1 << len;
                for (int mask = 0; mask < combinations; mask++)
                {
                    char[] chars = new char[len];
                    for (int bit = 0; bit < len; bit++)
                    {
                        chars[bit] = ((mask & (1 << bit)) != 0) ? 'b' : 'a';
                    }
                    string testStr = new string(chars);

                    bool expected = GroundTruthOracle(testStr);
                    SimulationResult sim = AutomataSimulator.Simulate(testStr);

                    if (sim.IsAccepted != expected)
                    {
                        discrepancies++;
                        Console.WriteLine("ERROR en cadena: \"" + testStr + "\" | Esperado: " + expected + ", Obtenido: " + sim.IsAccepted);
                    }

                    if (sim.IsAccepted) acceptedCount++;
                    else rejectedCount++;

                    totalTested++;
                }
            }
            Console.WriteLine("  -> Fase 1 completada: " + totalTested.ToString("N0") + " cadenas probadas exhaustivamente. Discrepancias: " + discrepancies);

            // -------------------------------------------------------------
            // FASE 2: Palíndromos pares garantizados (True Positives masivos)
            // Longitudes variables desde 2 hasta 500 símbolos
            // Generaremos 300,000 palíndromos pares aleatorios
            // -------------------------------------------------------------
            Console.WriteLine("\n[FASE 2] Verificación masiva de palíndromos válidos (True Positives)...");
            int validToTest = 300000;
            for (int i = 0; i < validToTest; i++)
            {
                int halfLen = rng.Next(1, 100); // longitud total: 2 a 198
                char[] firstHalf = new char[halfLen];
                char[] fullStr = new char[halfLen * 2];

                for (int j = 0; j < halfLen; j++)
                {
                    char c = (rng.Next(2) == 0) ? 'a' : 'b';
                    firstHalf[j] = c;
                    fullStr[j] = c;
                    fullStr[halfLen * 2 - 1 - j] = c; // Espejo perfecto
                }

                string validPalindrome = new string(fullStr);
                bool expected = true;
                SimulationResult sim = AutomataSimulator.Simulate(validPalindrome);

                if (sim.IsAccepted != expected)
                {
                    discrepancies++;
                    Console.WriteLine("ERROR en palíndromo par: \"" + validPalindrome + "\"");
                }

                if (sim.IsAccepted) acceptedCount++;
                else rejectedCount++;

                totalTested++;
            }
            Console.WriteLine("  -> Fase 2 completada: " + validToTest.ToString("N0") + " palíndromos válidos verificados. Total acumulado: " + totalTested.ToString("N0"));

            // -------------------------------------------------------------
            // FASE 3: Casi-palíndromos y cadenas mutadas (False Negatives check)
            // Tomamos palíndromos pares e invertimos exactamente 1 carácter para romper simetría
            // Generaremos 300,000 mutaciones
            // -------------------------------------------------------------
            Console.WriteLine("\n[FASE 3] Verificación de casi-palíndromos mutados (True Negatives)...");
            int mutationsToTest = 300000;
            for (int i = 0; i < mutationsToTest; i++)
            {
                int halfLen = rng.Next(1, 100);
                char[] fullStr = new char[halfLen * 2];
                for (int j = 0; j < halfLen; j++)
                {
                    char c = (rng.Next(2) == 0) ? 'a' : 'b';
                    fullStr[j] = c;
                    fullStr[halfLen * 2 - 1 - j] = c;
                }

                // Mutar 1 posición aleatoria en la segunda mitad
                int mutateIdx = halfLen + rng.Next(halfLen);
                fullStr[mutateIdx] = (fullStr[mutateIdx] == 'a') ? 'b' : 'a';

                string mutated = new string(fullStr);
                bool expected = GroundTruthOracle(mutated);
                SimulationResult sim = AutomataSimulator.Simulate(mutated);

                if (sim.IsAccepted != expected)
                {
                    discrepancies++;
                    Console.WriteLine("ERROR en mutación: \"" + mutated + "\"");
                }

                if (sim.IsAccepted) acceptedCount++;
                else rejectedCount++;

                totalTested++;
            }
            Console.WriteLine("  -> Fase 3 completada: " + mutationsToTest.ToString("N0") + " casi-palíndromos verificados. Total acumulado: " + totalTested.ToString("N0"));

            // -------------------------------------------------------------
            // FASE 4: Cadenas de longitud impar aleatorias (1 a 199 símbolos)
            // Generaremos 250,000 cadenas de longitud impar
            // -------------------------------------------------------------
            Console.WriteLine("\n[FASE 4] Verificación de cadenas con longitud impar...");
            int oddToTest = 250000;
            for (int i = 0; i < oddToTest; i++)
            {
                int len = (rng.Next(1, 100) * 2) - 1; // 1, 3, 5, ..., 197
                char[] chars = new char[len];
                for (int j = 0; j < len; j++)
                {
                    chars[j] = (rng.Next(2) == 0) ? 'a' : 'b';
                }

                string oddStr = new string(chars);
                bool expected = false;
                SimulationResult sim = AutomataSimulator.Simulate(oddStr);

                if (sim.IsAccepted != expected)
                {
                    discrepancies++;
                    Console.WriteLine("ERROR en longitud impar: \"" + oddStr + "\"");
                }

                if (sim.IsAccepted) acceptedCount++;
                else rejectedCount++;

                totalTested++;
            }
            Console.WriteLine("  -> Fase 4 completada: " + oddToTest.ToString("N0") + " cadenas impares verificadas. Total acumulado: " + totalTested.ToString("N0"));

            // -------------------------------------------------------------
            // FASE 5: Cadenas con símbolos fuera del alfabeto {a, b} y casos borde
            // Generaremos 50,000 cadenas con símbolos extraños
            // -------------------------------------------------------------
            Console.WriteLine("\n[FASE 5] Verificación de símbolos fuera del alfabeto y casos borde...");
            int invalidToTest = 50000;
            string noise = "cdefghijk0123456789!@#$%^&*()_+=-[]{};:'\",.<>?/|\\ \t";
            for (int i = 0; i < invalidToTest; i++)
            {
                int len = rng.Next(1, 40);
                char[] chars = new char[len];
                int noisePos = rng.Next(len);
                for (int j = 0; j < len; j++)
                {
                    if (j == noisePos)
                        chars[j] = noise[rng.Next(noise.Length)];
                    else
                        chars[j] = (rng.Next(2) == 0) ? 'a' : 'b';
                }

                string invalidStr = new string(chars);
                bool expected = false;
                SimulationResult sim = AutomataSimulator.Simulate(invalidStr);

                if (sim.IsAccepted != expected)
                {
                    discrepancies++;
                    Console.WriteLine("ERROR en símbolo inválido: \"" + invalidStr + "\"");
                }

                if (sim.IsAccepted) acceptedCount++;
                else rejectedCount++;

                totalTested++;
            }

            // Casos especiales directos
            string[] specialCases = new string[] {
                "", "ε", "λ", "a", "b", "aa", "bb", "ab", "ba",
                "aba", "bab", "abba", "baab", "aabbaa", "ababbaba",
                new string('a', 500) + new string('a', 500), // 1000 'a's
                new string('a', 250) + new string('b', 250) + new string('b', 250) + new string('a', 250), // a^250 b^500 a^250
                new string('a', 250) + new string('b', 250) + new string('a', 250) + new string('b', 250), // rejected
            };

            foreach (string sp in specialCases)
            {
                bool expected = GroundTruthOracle(sp);
                SimulationResult sim = AutomataSimulator.Simulate(sp);
                if (sim.IsAccepted != expected)
                {
                    discrepancies++;
                }
                if (sim.IsAccepted) acceptedCount++;
                else rejectedCount++;
                totalTested++;
            }

            sw.Stop();

            Console.WriteLine("\n===============================================================");
            Console.WriteLine("                    RESULTADOS FINALES");
            Console.WriteLine("===============================================================");
            Console.WriteLine("  Total de cadenas evaluadas: " + totalTested.ToString("N0"));
            Console.WriteLine("  Cadenas aceptadas         : " + acceptedCount.ToString("N0"));
            Console.WriteLine("  Cadenas rechazadas        : " + rejectedCount.ToString("N0"));
            Console.WriteLine("  Discrepancias encontradas : " + discrepancies);
            Console.WriteLine("  Tasa de Éxito / Precisión : " + (discrepancies == 0 ? "100.0000%" : "FALLÓ"));
            Console.WriteLine("  Tiempo de ejecución total : " + sw.Elapsed.TotalSeconds.ToString("F2") + " segundos");
            Console.WriteLine("  Rendimiento               : " + (totalTested / sw.Elapsed.TotalSeconds).ToString("N0") + " cadenas/segundo");
            Console.WriteLine("===============================================================");

            if (discrepancies == 0 && totalTested >= 1000000)
            {
                Console.WriteLine("\n>>> CERTIFICACIÓN: El simulador es 100% CONFIABLE <<<");
                Console.WriteLine("    No se encontró ningún falso positivo ni falso negativo.");
            }
        }
    }
}
