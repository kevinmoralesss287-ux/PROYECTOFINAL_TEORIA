using System;
using System.Collections.Generic;
using System.Text;

namespace AutomataPilaPalindromos
{
    public enum ActiveTransition
    {
        None,
        LoopS_A,       // 1: a / ε / a
        LoopS_B,       // 2: b / ε / b
        Transition_Eps,// 3: ε / ε / ε
        LoopF_B,       // 4: b / b / ε
        LoopF_A        // 5: a / a / ε
    }

    public class SimulationStep
    {
        public int StepIndex { get; set; }
        public string State { get; set; }             // "s" or "f"
        public string RemainingInput { get; set; }    // "Por leer" (e.g. "bba" or "ε")
        public string StackContent { get; set; }      // "Pila" (top-to-bottom, e.g. "ba" or "ε")
        public string TransitionApplied { get; set; } // Slide notation: "1: a/ε/a", "2: b/ε/b", "3: ε/ε/ε", "4: b/b/ε", "5: a/a/ε"
        public string ActionDescription { get; set; } // Detailed explanation (ω/α/β)
        public string InstantaneousDesc { get; set; } // [[estado, por_leer, pila]]
        public ActiveTransition TransitionType { get; set; }
        public bool? IsAccepted { get; set; }         // null = in progress, true = accepted, false = rejected

        public SimulationStep()
        {
            State = "s";
            RemainingInput = "ε";
            StackContent = "ε";
            TransitionApplied = "-";
            ActionDescription = "";
            InstantaneousDesc = "[[s, ε, ε]]";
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
            if (input == "" || input == "ε" || input == "λ" || input == "E" || (input == "e" && input.Length == 1 && rawInput != "e"))
            {
                input = "";
            }

            result.OriginalInput = input;

            // Validate alphabet Σ = {a, b}
            foreach (char c in input)
            {
                if (c != 'a' && c != 'b')
                {
                    result.IsValidAlphabet = false;
                    result.IsAccepted = false;
                    result.FinalMessage = "Cadena rechazada";
                    result.DetailedExplanation = string.Format(
                        "Error de alfabeto: El símbolo '{0}' no pertenece a Σ = {{a, b}}. El autómata se detiene sin transición válida.", c);

                    SimulationStep errStep = new SimulationStep();
                    errStep.StepIndex = 1;
                    errStep.State = "s";
                    errStep.RemainingInput = input;
                    errStep.StackContent = "ε";
                    errStep.TransitionApplied = "Bloqueo (Σ)";
                    errStep.InstantaneousDesc = string.Format("[[s, {0}, ε]]", input);
                    errStep.ActionDescription = string.Format("Símbolo inválido '{0}' ∉ Σ={{a, b}}.", c);
                    errStep.IsAccepted = false;
                    result.Steps.Add(errStep);
                    return result;
                }
            }

            // Case 1: Empty string (ε) -> length 0 (even)
            if (input.Length == 0)
            {
                result.IsEvenLength = true;
                result.IsAccepted = true;
                result.FinalMessage = "Cadena aceptada";
                result.DetailedExplanation = "[[s, ε, ε]] ⊢_M [[f, ε, ε]] con f ∈ F. La cadena vacía (ε) tiene longitud 0 (par), el autómata transita con 3: ε/ε/ε a 'f' y termina con pila vacía.";

                SimulationStep step0 = new SimulationStep();
                step0.StepIndex = 1;
                step0.State = "s";
                step0.RemainingInput = "ε";
                step0.StackContent = "ε";
                step0.TransitionApplied = "-";
                step0.InstantaneousDesc = "[[s, ε, ε]]";
                step0.ActionDescription = "Configuración inicial en estado s, entrada ε, pila ε.";
                step0.TransitionType = ActiveTransition.None;
                result.Steps.Add(step0);

                SimulationStep step1 = new SimulationStep();
                step1.StepIndex = 2;
                step1.State = "f";
                step1.RemainingInput = "ε";
                step1.StackContent = "ε";
                step1.TransitionApplied = "3: ε/ε/ε";
                step1.InstantaneousDesc = "[[f, ε, ε]]";
                step1.ActionDescription = "Entrada: ε | Sale: ε | Entra: ε. Alcanza [[f, ε, ε]], f ∈ F (Aceptada).";
                step1.TransitionType = ActiveTransition.Transition_Eps;
                step1.IsAccepted = true;
                result.Steps.Add(step1);

                return result;
            }

            int len = input.Length;
            bool isEven = (len % 2 == 0);
            result.IsEvenLength = isEven;

            List<char> stack = new List<char>(); // Index 0 = top of stack
            int stepCounter = 1;

            // Initial configuration (blank transition, matching slide trace)
            SimulationStep initStep = new SimulationStep();
            initStep.StepIndex = stepCounter++;
            initStep.State = "s";
            initStep.RemainingInput = input;
            initStep.StackContent = FormatStack(stack);
            initStep.TransitionApplied = "-";
            initStep.InstantaneousDesc = string.Format("[[s, {0}, ε]]", input);
            initStep.ActionDescription = string.Format("Configuración inicial con w = \"{0}\".", input);
            initStep.TransitionType = ActiveTransition.None;
            result.Steps.Add(initStep);

            if (isEven)
            {
                int half = len / 2;

                // Phase 1: State s — read first half (w) and push onto stack
                for (int i = 0; i < half; i++)
                {
                    char c = input[i];
                    stack.Insert(0, c);
                    string remaining = input.Substring(i + 1);
                    string remText = remaining.Length > 0 ? remaining : "ε";
                    string stackText = FormatStack(stack);

                    SimulationStep pushStep = new SimulationStep();
                    pushStep.StepIndex = stepCounter++;
                    pushStep.State = "s";
                    pushStep.RemainingInput = remText;
                    pushStep.StackContent = stackText;
                    pushStep.InstantaneousDesc = string.Format("[[s, {0}, {1}]]", remText, stackText);

                    if (c == 'a')
                    {
                        pushStep.TransitionApplied = "1: a/ε/a";
                        pushStep.TransitionType = ActiveTransition.LoopS_A;
                    }
                    else
                    {
                        pushStep.TransitionApplied = "2: b/ε/b";
                        pushStep.TransitionType = ActiveTransition.LoopS_B;
                    }

                    pushStep.ActionDescription = string.Format("Entrada: {0} | Sale: ε | Entra: {0} (almacena 1ª mitad).", c);
                    result.Steps.Add(pushStep);
                }

                // Phase 2: Midpoint transition 3: ε/ε/ε from s to f
                string remAtMid = input.Substring(half);
                string midRemText = remAtMid.Length > 0 ? remAtMid : "ε";
                string midStackText = FormatStack(stack);

                SimulationStep epsStep = new SimulationStep();
                epsStep.StepIndex = stepCounter++;
                epsStep.State = "f";
                epsStep.RemainingInput = midRemText;
                epsStep.StackContent = midStackText;
                epsStep.TransitionApplied = "3: ε/ε/ε";
                epsStep.TransitionType = ActiveTransition.Transition_Eps;
                epsStep.InstantaneousDesc = string.Format("[[f, {0}, {1}]]", midRemText, midStackText);
                epsStep.ActionDescription = "Entrada: ε | Sale: ε | Entra: ε (mitad alcanzada, pasa a estado f).";
                result.Steps.Add(epsStep);

                // Phase 3: State f — read second half (w^R) and pop matching symbols
                for (int i = half; i < len; i++)
                {
                    char c = input[i];
                    if (stack.Count == 0)
                    {
                        string rem = input.Substring(i);
                        SimulationStep failStep = new SimulationStep();
                        failStep.StepIndex = stepCounter++;
                        failStep.State = "f";
                        failStep.RemainingInput = rem;
                        failStep.StackContent = "ε";
                        failStep.TransitionApplied = "Bloqueo";
                        failStep.InstantaneousDesc = string.Format("[[f, {0}, ε]]", rem);
                        failStep.ActionDescription = string.Format("Sin transición: lee '{0}', pero la pila está vacía.", c);
                        failStep.TransitionType = ActiveTransition.None;
                        failStep.IsAccepted = false;
                        result.Steps.Add(failStep);

                        result.IsAccepted = false;
                        result.FinalMessage = "Cadena rechazada";
                        result.DetailedExplanation = "La pila se vació antes de terminar de leer la cadena.";
                        return result;
                    }

                    char top = stack[0];
                    if (c == top)
                    {
                        stack.RemoveAt(0);
                        string remaining = input.Substring(i + 1);
                        string remText = remaining.Length > 0 ? remaining : "ε";
                        string stackText = FormatStack(stack);

                        SimulationStep matchStep = new SimulationStep();
                        matchStep.StepIndex = stepCounter++;
                        matchStep.State = "f";
                        matchStep.RemainingInput = remText;
                        matchStep.StackContent = stackText;
                        matchStep.InstantaneousDesc = string.Format("[[f, {0}, {1}]]", remText, stackText);

                        if (c == 'a')
                        {
                            matchStep.TransitionApplied = "5: a/a/ε";
                            matchStep.TransitionType = ActiveTransition.LoopF_A;
                        }
                        else
                        {
                            matchStep.TransitionApplied = "4: b/b/ε";
                            matchStep.TransitionType = ActiveTransition.LoopF_B;
                        }

                        bool isFinalAccept = (i == len - 1 && stack.Count == 0);
                        if (isFinalAccept)
                        {
                            matchStep.ActionDescription = string.Format("Entrada: {0} | Sale: {0} | Entra: ε. Alcanza [[f, ε, ε]], f ∈ F.", c);
                            matchStep.IsAccepted = true;
                        }
                        else
                        {
                            matchStep.ActionDescription = string.Format("Entrada: {0} | Sale: {0} | Entra: ε (coincide con tope).", c);
                        }

                        result.Steps.Add(matchStep);
                    }
                    else
                    {
                        string remaining = input.Substring(i);
                        string stackText = FormatStack(stack);
                        SimulationStep mismatchStep = new SimulationStep();
                        mismatchStep.StepIndex = stepCounter++;
                        mismatchStep.State = "f";
                        mismatchStep.RemainingInput = remaining;
                        mismatchStep.StackContent = stackText;
                        mismatchStep.TransitionApplied = "Bloqueo";
                        mismatchStep.InstantaneousDesc = string.Format("[[f, {0}, {1}]]", remaining, stackText);
                        mismatchStep.ActionDescription = string.Format("Discrepancia: lee '{0}' pero el tope de pila es '{1}'. No hay transición.", c, top);
                        mismatchStep.TransitionType = ActiveTransition.None;
                        mismatchStep.IsAccepted = false;
                        result.Steps.Add(mismatchStep);

                        result.IsAccepted = false;
                        result.FinalMessage = "Cadena rechazada";
                        result.DetailedExplanation = string.Format(
                            "No existe cálculo que alcance [[f, ε, ε]]: en la posición {0} se lee '{1}' pero el tope de la pila es '{2}' (no cumple w w^R).",
                            i + 1, c, top);
                        return result;
                    }
                }

                if (stack.Count == 0)
                {
                    result.IsAccepted = true;
                    result.FinalMessage = "Cadena aceptada";
                    result.DetailedExplanation = string.Format(
                        "[[s, {0}, ε]] ⊢*_M [[f, ε, ε]] con f ∈ F. La cadena \"{0}\" tiene longitud par ({1}) y forma w w^R (w = \"{2}\").",
                        input, len, input.Substring(0, half));
                    return result;
                }
            }
            else
            {
                // Odd length: cannot reach [[f, ε, ε]]
                int k = len / 2;

                for (int i = 0; i < k; i++)
                {
                    char c = input[i];
                    stack.Insert(0, c);
                    string remaining = input.Substring(i + 1);
                    string stackText = FormatStack(stack);

                    SimulationStep pushStep = new SimulationStep();
                    pushStep.StepIndex = stepCounter++;
                    pushStep.State = "s";
                    pushStep.RemainingInput = remaining;
                    pushStep.StackContent = stackText;
                    pushStep.InstantaneousDesc = string.Format("[[s, {0}, {1}]]", remaining, stackText);

                    if (c == 'a')
                    {
                        pushStep.TransitionApplied = "1: a/ε/a";
                        pushStep.TransitionType = ActiveTransition.LoopS_A;
                    }
                    else
                    {
                        pushStep.TransitionApplied = "2: b/ε/b";
                        pushStep.TransitionType = ActiveTransition.LoopS_B;
                    }

                    pushStep.ActionDescription = string.Format("Entrada: {0} | Sale: ε | Entra: {0}.", c);
                    result.Steps.Add(pushStep);
                }

                // Transition 3: ε/ε/ε to f
                string remMid = input.Substring(k);
                string midStack = FormatStack(stack);
                SimulationStep epsStep = new SimulationStep();
                epsStep.StepIndex = stepCounter++;
                epsStep.State = "f";
                epsStep.RemainingInput = remMid;
                epsStep.StackContent = midStack;
                epsStep.TransitionApplied = "3: ε/ε/ε";
                epsStep.TransitionType = ActiveTransition.Transition_Eps;
                epsStep.InstantaneousDesc = string.Format("[[f, {0}, {1}]]", remMid, midStack);
                epsStep.ActionDescription = "Entrada: ε | Sale: ε | Entra: ε (pasa a estado f).";
                result.Steps.Add(epsStep);

                for (int i = k; i < len; i++)
                {
                    char c = input[i];
                    if (stack.Count == 0)
                    {
                        string remaining = input.Substring(i);
                        SimulationStep failStep = new SimulationStep();
                        failStep.StepIndex = stepCounter++;
                        failStep.State = "f";
                        failStep.RemainingInput = remaining;
                        failStep.StackContent = "ε";
                        failStep.TransitionApplied = "Bloqueo";
                        failStep.InstantaneousDesc = string.Format("[[f, {0}, ε]]", remaining);
                        failStep.ActionDescription = string.Format("Pila vacía mientras resta '{0}' por leer. Se detiene.", remaining);
                        failStep.TransitionType = ActiveTransition.None;
                        failStep.IsAccepted = false;
                        result.Steps.Add(failStep);
                        break;
                    }

                    char top = stack[0];
                    if (c == top)
                    {
                        stack.RemoveAt(0);
                        string remaining = input.Substring(i + 1);
                        string remText = remaining.Length > 0 ? remaining : "ε";
                        string stackText = FormatStack(stack);

                        SimulationStep matchStep = new SimulationStep();
                        matchStep.StepIndex = stepCounter++;
                        matchStep.State = "f";
                        matchStep.RemainingInput = remText;
                        matchStep.StackContent = stackText;
                        matchStep.InstantaneousDesc = string.Format("[[f, {0}, {1}]]", remText, stackText);

                        if (c == 'a')
                        {
                            matchStep.TransitionApplied = "5: a/a/ε";
                            matchStep.TransitionType = ActiveTransition.LoopF_A;
                        }
                        else
                        {
                            matchStep.TransitionApplied = "4: b/b/ε";
                            matchStep.TransitionType = ActiveTransition.LoopF_B;
                        }
                        matchStep.ActionDescription = string.Format("Entrada: {0} | Sale: {0} | Entra: ε.", c);
                        result.Steps.Add(matchStep);
                    }
                    else
                    {
                        string remaining = input.Substring(i);
                        string stackText = FormatStack(stack);
                        SimulationStep mismatchStep = new SimulationStep();
                        mismatchStep.StepIndex = stepCounter++;
                        mismatchStep.State = "f";
                        mismatchStep.RemainingInput = remaining;
                        mismatchStep.StackContent = stackText;
                        mismatchStep.TransitionApplied = "Bloqueo";
                        mismatchStep.InstantaneousDesc = string.Format("[[f, {0}, {1}]]", remaining, stackText);
                        mismatchStep.ActionDescription = string.Format("Discrepancia: lee '{0}' pero tope es '{1}'. Se detiene.", c, top);
                        mismatchStep.TransitionType = ActiveTransition.None;
                        mismatchStep.IsAccepted = false;
                        result.Steps.Add(mismatchStep);
                        break;
                    }
                }

                result.IsAccepted = false;
                result.FinalMessage = "Cadena rechazada";
                result.DetailedExplanation = string.Format(
                    "La cadena \"{0}\" tiene longitud IMPAR ({1} símbolos). Ningún cálculo puede alcanzar [[f, ε, ε]] porque w w^R exige longitud par.",
                    input, len);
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
