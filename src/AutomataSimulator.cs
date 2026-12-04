using System.Collections.Generic;

namespace AutomataPilaPalindromos
{
    // El valor de cada transición corresponde a su número en la tabla.
    public enum ActiveTransition { None, LoopS_A, LoopS_B, Transition_Eps, LoopF_B, LoopF_A }

    public class SimulationStep
    {
        public int StepIndex { get; set; }
        public string State { get; set; }
        public string RemainingInput { get; set; }
        public string StackContent { get; set; }
        public string ActionDescription { get; set; }
        public ActiveTransition TransitionType { get; set; }
    }

    public class SimulationResult
    {
        public string OriginalInput { get; set; }
        public bool IsAccepted { get; set; }
        public string FinalMessage { get { return IsAccepted ? "Cadena aceptada" : "Cadena rechazada"; } }
        public string DetailedExplanation { get; set; }
        public List<SimulationStep> Steps { get; } = new List<SimulationStep>();
    }

    public static class AutomataSimulator
    {
        public static SimulationResult Simulate(string rawInput)
        {
            string input = rawInput ?? "";
            if (input == "ε" || input == "λ") input = "";

            SimulationResult result = new SimulationResult { OriginalInput = input };
            Stack<char> stack = new Stack<char>();
            AddStep(result, "s", 0, stack, ActiveTransition.None, "Configuración inicial.");

            foreach (char symbol in input)
            {
                if (symbol == 'a' || symbol == 'b') continue;
                result.DetailedExplanation = "El símbolo «" + symbol + "» está fuera del alfabeto {a, b}.";
                return result;
            }

            // Para mostrar una traza, se cambia de estado al llegar a la mitad.
            int middle = input.Length / 2;
            for (int i = 0; i < middle; i++)
            {
                char symbol = input[i];
                stack.Push(symbol);
                AddStep(result, "s", i + 1, stack, symbol == 'a' ? ActiveTransition.LoopS_A : ActiveTransition.LoopS_B,
                    "Se apila «" + symbol + "».");
            }

            AddStep(result, "f", middle, stack, ActiveTransition.Transition_Eps, "Se pasa a f sin leer ni desapilar.");
            for (int i = middle; i < input.Length; i++)
            {
                char symbol = input[i];
                if (stack.Count == 0 || stack.Peek() != symbol)
                {
                    // El bloqueo no agrega una fila porque el autómata no realizó otra transición.
                    if (input.Length % 2 != 0)
                        result.DetailedExplanation = "La cadena tiene longitud impar.";
                    else
                        result.DetailedExplanation = "Al leer «" + symbol + "», el tope de la pila es «" + stack.Peek() + "».";
                    return result;
                }

                stack.Pop();
                AddStep(result, "f", i + 1, stack, symbol == 'b' ? ActiveTransition.LoopF_B : ActiveTransition.LoopF_A,
                    "Se lee y se desapila «" + symbol + "».");
            }

            result.IsAccepted = true;
            result.DetailedExplanation = "Se leyó toda la cadena y el autómata terminó en f con la pila vacía.";
            return result;
        }

        private static void AddStep(SimulationResult result, string state, int consumed, Stack<char> stack,
            ActiveTransition transition, string description)
        {
            string remaining = result.OriginalInput.Substring(consumed);
            result.Steps.Add(new SimulationStep
            {
                StepIndex = result.Steps.Count + 1,
                State = state,
                RemainingInput = remaining.Length == 0 ? "ε" : remaining,
                StackContent = stack.Count == 0 ? "ε" : new string(stack.ToArray()),
                TransitionType = transition,
                ActionDescription = description
            });
        }
    }
}
