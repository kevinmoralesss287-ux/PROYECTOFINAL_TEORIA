using System;
using System.Collections.Generic;
using System.Text;

namespace AutomataPilaPalindromos
{
    public enum ActiveTransition
    {
        None,
        LoopS_A,       // a / ε / a
        LoopS_B,       // b / ε / b
        Transition_Eps,// ε / ε / ε
        LoopF_B,       // b / b / ε
        LoopF_A        // a / a / ε
    }

    public class SimulationStep
    {
        public int StepIndex { get; set; }
        public string State { get; set; }           // "s" or "f"
        public string RemainingInput { get; set; }  // "Por leer" (e.g. "bba" or "ε")
        public string StackContent { get; set; }    // "Pila" (top-to-bottom, e.g. "ba" or "ε")
        public string TransitionApplied { get; set; } // e.g. "a / ε / a"
        public string ActionDescription { get; set; } // Explanation
        public ActiveTransition TransitionType { get; set; }
        public bool? IsAccepted { get; set; }       // null = in progress, true = accepted, false = rejected

        public SimulationStep()
        {
            State = "s";
            RemainingInput = "ε";
            StackContent = "ε";
            TransitionApplied = "-";
            ActionDescription = "";
            TransitionType = ActiveTransition.None;
            IsAccepted = null;
        }
    }

    public class SimulationResult
    {
        public string OriginalInput { get; set; }
        public bool IsValidAlphabet { get; set; }
        public bool IsEvenLength { get; set; }
        public bool IsAccepted { get; set; }
        public string FinalMessage { get; set; }
        public string DetailedExplanation { get; set; }
        public List<SimulationStep> Steps { get; set; }

        public SimulationResult()
        {
            Steps = new List<SimulationStep>();
            IsValidAlphabet = true;
            IsEvenLength = true;
            IsAccepted = false;
            FinalMessage = "";
            DetailedExplanation = "";
        }
    }

    public static class AutomataSimulator
    {
        public static SimulationResult Simulate(string rawInput)
        {
            SimulationResult result = new SimulationResult();
            string input = rawInput ?? "";

            // Support lambda/epsilon character or empty string as empty input
            if (input == "" || input == "ε" || input == "λ" || input == "E" || input == "e" && input.Length == 1 && rawInput != "e")
            {
                input = "";
            }

            result.OriginalInput = input;

            // Validate alphabet {a, b}
            foreach (char c in input)
            {
                if (c != 'a' && c != 'b')
                {
                    result.IsValidAlphabet = false;
                    result.IsAccepted = false;
                    result.FinalMessage = "Cadena rechazada";
                    result.DetailedExplanation = string.Format(
                        "Error en el alfabeto: El símbolo '{0}' no pertenece al alfabeto Σ = {{a, b}}.", c);

                    SimulationStep errStep = new SimulationStep();
                    errStep.StepIndex = 1;
                    errStep.State = "s";
                    errStep.RemainingInput = input;
                    errStep.StackContent = "ε";
                    errStep.TransitionApplied = "Error de alfabeto";
                    errStep.ActionDescription = string.Format("Símbolo inválido '{0}' detectado.", c);
                    errStep.IsAccepted = false;
                    result.Steps.Add(errStep);
                    return result;
                }
            }

            // Case 1: Empty string (epsilon) -> length 0 (even)
            if (input.Length == 0)
            {
                result.IsEvenLength = true;
                result.IsAccepted = true;
                result.FinalMessage = "Cadena aceptada";
                result.DetailedExplanation = "La cadena vacía (ε) tiene longitud 0 (número par). El autómata transita a 'f' mediante ε / ε / ε con la pila vacía y entrada agotada, por lo que es ACEPTADA.";

                // Step 0: Initial
                SimulationStep step0 = new SimulationStep();
                step0.StepIndex = 1;
                step0.State = "s";
                step0.RemainingInput = "ε";
                step0.StackContent = "ε";
                step0.TransitionApplied = "Inicio";
                step0.ActionDescription = "Configuración inicial. Estado inicial 's', pila vacía.";
                step0.TransitionType = ActiveTransition.None;
                result.Steps.Add(step0);

                // Step 1: Epsilon transition to final state f
                SimulationStep step1 = new SimulationStep();
                step1.StepIndex = 2;
                step1.State = "f";
                step1.RemainingInput = "ε";
                step1.StackContent = "ε";
                step1.TransitionApplied = "ε / ε / ε";
                step1.ActionDescription = "Transición espontánea ε/ε/ε al estado de aceptación 'f'.";
                step1.TransitionType = ActiveTransition.Transition_Eps;
                result.Steps.Add(step1);

                // Step 2: Final accepted
                SimulationStep step2 = new SimulationStep();
                step2.StepIndex = 3;
                step2.State = "f";
                step2.RemainingInput = "ε";
                step2.StackContent = "ε";
                step2.TransitionApplied = "Aceptación";
                step2.ActionDescription = "Cadena aceptada: entrada agotada, pila vacía y en estado de aceptación 'f'.";
                step2.TransitionType = ActiveTransition.None;
                step2.IsAccepted = true;
                result.Steps.Add(step2);

                return result;
            }

            // Check even length
            int len = input.Length;
            bool isEven = (len % 2 == 0);
            result.IsEvenLength = isEven;

            List<char> stack = new List<char>(); // Stack: index 0 is top
            int stepCounter = 1;

            // Step 0: Initial state
            SimulationStep initStep = new SimulationStep();
            initStep.StepIndex = stepCounter++;
            initStep.State = "s";
            initStep.RemainingInput = input;
            initStep.StackContent = FormatStack(stack);
            initStep.TransitionApplied = "Inicio";
            initStep.ActionDescription = string.Format("Inicio de la simulación con la cadena \"{0}\".", input);
            initStep.TransitionType = ActiveTransition.None;
            result.Steps.Add(initStep);

            if (isEven)
            {
                int half = len / 2;

                // Phase 1: In state s, read first half and push onto stack
                for (int i = 0; i < half; i++)
                {
                    char c = input[i];
                    stack.Insert(0, c); // Push to top

                    SimulationStep pushStep = new SimulationStep();
                    pushStep.StepIndex = stepCounter++;
                    pushStep.State = "s";
                    string remaining = input.Substring(i + 1);
                    pushStep.RemainingInput = remaining.Length > 0 ? remaining : "ε";
                    pushStep.StackContent = FormatStack(stack);

                    if (c == 'a')
                    {
                        pushStep.TransitionApplied = "a / ε / a";
                        pushStep.TransitionType = ActiveTransition.LoopS_A;
                    }
                    else
                    {
                        pushStep.TransitionApplied = "b / ε / b";
                        pushStep.TransitionType = ActiveTransition.LoopS_B;
                    }

                    pushStep.ActionDescription = string.Format("Lee '{0}', no desapila nada, apila '{0}' en la pila.", c);
                    result.Steps.Add(pushStep);
                }

                // Phase 2: Non-deterministic midpoint transition ε / ε / ε from s to f
                SimulationStep epsStep = new SimulationStep();
                epsStep.StepIndex = stepCounter++;
                epsStep.State = "f";
                string remAtMid = input.Substring(half);
                epsStep.RemainingInput = remAtMid.Length > 0 ? remAtMid : "ε";
                epsStep.StackContent = FormatStack(stack);
                epsStep.TransitionApplied = "ε / ε / ε";
                epsStep.TransitionType = ActiveTransition.Transition_Eps;
                epsStep.ActionDescription = "Punto medio alcanzado. Transición espontánea ε/ε/ε de 's' a 'f' para iniciar fase de comparación.";
                result.Steps.Add(epsStep);

                // Phase 3: In state f, read second half and pop matching symbols
                bool errorOccurred = false;
                for (int i = half; i < len; i++)
                {
                    char c = input[i];
                    if (stack.Count == 0)
                    {
                        // Stack underflow
                        SimulationStep failStep = new SimulationStep();
                        failStep.StepIndex = stepCounter++;
                        failStep.State = "f";
                        string remaining = input.Substring(i);
                        failStep.RemainingInput = remaining;
                        failStep.StackContent = "ε";
                        failStep.TransitionApplied = "Bloqueo";
                        failStep.ActionDescription = string.Format("Error: Símbolo '{0}' por leer, pero la pila está vacía.", c);
                        failStep.TransitionType = ActiveTransition.None;
                        failStep.IsAccepted = false;
                        result.Steps.Add(failStep);
                        errorOccurred = true;
                        break;
                    }

                    char top = stack[0];
                    if (c == top)
                    {
                        // Match! Pop from stack
                        stack.RemoveAt(0);

                        SimulationStep matchStep = new SimulationStep();
                        matchStep.StepIndex = stepCounter++;
                        matchStep.State = "f";
                        string remaining = input.Substring(i + 1);
                        matchStep.RemainingInput = remaining.Length > 0 ? remaining : "ε";
                        matchStep.StackContent = FormatStack(stack);

                        if (c == 'a')
                        {
                            matchStep.TransitionApplied = "a / a / ε";
                            matchStep.TransitionType = ActiveTransition.LoopF_A;
                        }
                        else
                        {
                            matchStep.TransitionApplied = "b / b / ε";
                            matchStep.TransitionType = ActiveTransition.LoopF_B;
                        }

                        matchStep.ActionDescription = string.Format("Lee '{0}', coincide con el tope de la pila '{1}', desapila '{1}'.", c, top);
                        result.Steps.Add(matchStep);
                    }
                    else
                    {
                        // Mismatch!
                        SimulationStep mismatchStep = new SimulationStep();
                        mismatchStep.StepIndex = stepCounter++;
                        mismatchStep.State = "f";
                        string remaining = input.Substring(i);
                        mismatchStep.RemainingInput = remaining;
                        mismatchStep.StackContent = FormatStack(stack);
                        mismatchStep.TransitionApplied = "Bloqueo";
                        mismatchStep.ActionDescription = string.Format("Discrepancia: Se lee '{0}' pero el tope de la pila es '{1}'. No existe transición válida.", c, top);
                        mismatchStep.TransitionType = ActiveTransition.None;
                        mismatchStep.IsAccepted = false;
                        result.Steps.Add(mismatchStep);

                        result.IsAccepted = false;
                        result.FinalMessage = "Cadena rechazada";
                        result.DetailedExplanation = string.Format("La cadena tiene longitud par ({0}), pero no es un palíndromo simétrico (w != w^R). En la posición {1}, se leyó '{2}' mientras que el tope de la pila esperaba '{3}'.", len, i + 1, c, top);
                        return result;
                    }
                }

                if (!errorOccurred)
                {
                    if (stack.Count == 0)
                    {
                        SimulationStep finalStep = new SimulationStep();
                        finalStep.StepIndex = stepCounter++;
                        finalStep.State = "f";
                        finalStep.RemainingInput = "ε";
                        finalStep.StackContent = "ε";
                        finalStep.TransitionApplied = "Aceptación";
                        finalStep.ActionDescription = "Cadena aceptada: toda la entrada fue procesada, la pila quedó vacía y el autómata finalizó en el estado de aceptación 'f'.";
                        finalStep.TransitionType = ActiveTransition.None;
                        finalStep.IsAccepted = true;
                        result.Steps.Add(finalStep);

                        result.IsAccepted = true;
                        result.FinalMessage = "Cadena aceptada";
                        result.DetailedExplanation = string.Format("¡Cadena aceptada! La cadena \"{0}\" tiene longitud par ({1}) y cumple con la forma w w^R. La primera mitad fue apilada y la segunda mitad coincidió exactamente en orden inverso.", input, len);
                        return result;
                    }
                    else
                    {
                        SimulationStep failStep = new SimulationStep();
                        failStep.StepIndex = stepCounter++;
                        failStep.State = "f";
                        failStep.RemainingInput = "ε";
                        failStep.StackContent = FormatStack(stack);
                        failStep.TransitionApplied = "Rechazo";
                        failStep.ActionDescription = "La entrada terminó pero la pila aún contiene símbolos.";
                        failStep.TransitionType = ActiveTransition.None;
                        failStep.IsAccepted = false;
                        result.Steps.Add(failStep);

                        result.IsAccepted = false;
                        result.FinalMessage = "Cadena rechazada";
                        result.DetailedExplanation = "La cadena fue consumida pero la pila no quedó vacía.";
                        return result;
                    }
                }
            }
            else
            {
                // Odd length: (e.g. "aba", "a", "abbba")
                // Cannot be a member of L = { w w^R } because even length is strictly required.
                int k = len / 2; // integer division: floor

                // Push first k symbols
                for (int i = 0; i < k; i++)
                {
                    char c = input[i];
                    stack.Insert(0, c);

                    SimulationStep pushStep = new SimulationStep();
                    pushStep.StepIndex = stepCounter++;
                    pushStep.State = "s";
                    string remaining = input.Substring(i + 1);
                    pushStep.RemainingInput = remaining;
                    pushStep.StackContent = FormatStack(stack);

                    if (c == 'a')
                    {
                        pushStep.TransitionApplied = "a / ε / a";
                        pushStep.TransitionType = ActiveTransition.LoopS_A;
                    }
                    else
                    {
                        pushStep.TransitionApplied = "b / ε / b";
                        pushStep.TransitionType = ActiveTransition.LoopS_B;
                    }

                    pushStep.ActionDescription = string.Format("Lee '{0}', apila '{0}' en la pila.", c);
                    result.Steps.Add(pushStep);
                }

                // Try epsilon transition to f
                SimulationStep epsStep = new SimulationStep();
                epsStep.StepIndex = stepCounter++;
                epsStep.State = "f";
                string remAtMid = input.Substring(k);
                epsStep.RemainingInput = remAtMid;
                epsStep.StackContent = FormatStack(stack);
                epsStep.TransitionApplied = "ε / ε / ε";
                epsStep.TransitionType = ActiveTransition.Transition_Eps;
                epsStep.ActionDescription = "Intento de transición al estado 'f' en el centro aproximado.";
                result.Steps.Add(epsStep);

                // In state f, pop as many as possible
                for (int i = k; i < len; i++)
                {
                    char c = input[i];
                    if (stack.Count == 0)
                    {
                        SimulationStep failStep = new SimulationStep();
                        failStep.StepIndex = stepCounter++;
                        failStep.State = "f";
                        string remaining = input.Substring(i);
                        failStep.RemainingInput = remaining;
                        failStep.StackContent = "ε";
                        failStep.TransitionApplied = "Bloqueo (Pila Vacía)";
                        failStep.ActionDescription = string.Format("Fallo: Queda '{0}' por leer, pero la pila se ha vaciado.", remaining);
                        failStep.TransitionType = ActiveTransition.None;
                        failStep.IsAccepted = false;
                        result.Steps.Add(failStep);
                        break;
                    }

                    char top = stack[0];
                    if (c == top)
                    {
                        stack.RemoveAt(0);
                        SimulationStep matchStep = new SimulationStep();
                        matchStep.StepIndex = stepCounter++;
                        matchStep.State = "f";
                        string remaining = input.Substring(i + 1);
                        matchStep.RemainingInput = remaining.Length > 0 ? remaining : "ε";
                        matchStep.StackContent = FormatStack(stack);

                        if (c == 'a')
                        {
                            matchStep.TransitionApplied = "a / a / ε";
                            matchStep.TransitionType = ActiveTransition.LoopF_A;
                        }
                        else
                        {
                            matchStep.TransitionApplied = "b / b / ε";
                            matchStep.TransitionType = ActiveTransition.LoopF_B;
                        }
                        matchStep.ActionDescription = string.Format("Lee '{0}', coincide con tope '{1}', desapila.", c, top);
                        result.Steps.Add(matchStep);
                    }
                    else
                    {
                        SimulationStep mismatchStep = new SimulationStep();
                        mismatchStep.StepIndex = stepCounter++;
                        mismatchStep.State = "f";
                        string remaining = input.Substring(i);
                        mismatchStep.RemainingInput = remaining;
                        mismatchStep.StackContent = FormatStack(stack);
                        mismatchStep.TransitionApplied = "Bloqueo";
                        mismatchStep.ActionDescription = string.Format("Discrepancia: Se lee '{0}' pero el tope de la pila es '{1}'.", c, top);
                        mismatchStep.TransitionType = ActiveTransition.None;
                        mismatchStep.IsAccepted = false;
                        result.Steps.Add(mismatchStep);
                        break;
                    }
                }

                result.IsAccepted = false;
                result.FinalMessage = "Cadena rechazada";
                result.DetailedExplanation = string.Format("La cadena \"{0}\" tiene longitud IMPAR ({1} símbolos). El lenguaje de palíndromos w w^R requiere estrictamente un número PAR de símbolos (longitud = 2n).", input, len);
            }

            return result;
        }

        private static string FormatStack(List<char> stack)
        {
            if (stack == null || stack.Count == 0)
                return "ε";
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < stack.Count; i++)
            {
                sb.Append(stack[i]);
            }
            return sb.ToString();
        }
    }
}
