# Teoría de la computación

Simulador de autómata de pila para palíndromos pares sobre el alfabeto {a, b}.

![Traza para abba](capturas/captura_abba.png)

## Abrir el simulador

Extrae todo el ZIP y abre `SimuladorAutomataPila.exe` en Windows x64. El
ejecutable lleva incluido el runtime de .NET.

Para ejecutar el código en VS Code, abre la carpeta con el archivo
`SimuladorAutomataPila.csproj` y ejecuta `dotnet run` con el SDK de .NET 10.
`build.bat` compila el proyecto en modo Release.

## Probar una cadena

1. Escribe una cadena con `a` y `b`.
2. Selecciona **Iniciar simulación** o usa **Enter** para avanzar un paso.
   La flecha izquierda retrocede cuando la tabla tiene el foco.
3. Prueba `abba` para ver la configuración inicial y las transiciones del 1 al 5.
   Prueba `aba` o `ab` para ver un rechazo.

Las cuatro columnas de la traza son Estado, Por leer, Pila y Transición.
El primer símbolo que aparece en Pila es el tope. En la interfaz, el símbolo
`ε` aparece en el diagrama y representa la entrada restante o la pila vacía
en la traza.

### Definición formal del autómata

Siguiendo la notación vista en clase (Unidad 4: Autómatas de Pila), el autómata está definido por el séxtuplo:

$$M = (K, \Sigma, \Gamma, \Delta, s, F)$$

- **Estados:** $K = \{s, f\}$
- **Alfabeto de entrada:** $\Sigma = \{a, b\}$
- **Alfabeto de la pila:** $\Gamma = \{a, b\}$
- **Estado inicial:** $s$
- **Estados finales:** $F = \{f\}$
- **Transiciones ($\omega / \alpha / \beta$):**
  1. `1: a / ε → a` — En `s`, lee `a` y la apila.
  2. `2: b / ε → b` — En `s`, lee `b` y la apila.
  3. `3: ε / ε → ε` — Transición espontánea de `s` a `f` en el punto medio.
  4. `4: b / b → ε` — En `f`, lee `b` y desapila `b`.
  5. `5: a / a → ε` — En `f`, lee `a` y desapila `a`.

Una cadena $w \in \Sigma^*$ es aceptada si y sólo si existe un cálculo tal que:

$$[[s, w, \varepsilon]] \vdash^*_M [[f, \varepsilon, \varepsilon]]$$

es decir, se consume toda la entrada, la pila queda vacía y el autómata termina en el estado de aceptación $f$.

## Código fuente

- `MainForm.cs` contiene la ventana, sus controles y el avance de la traza.
- `AutomataSimulator.cs` genera las configuraciones y determina la aceptación.
- `AutomatonRenderer.cs` dibuja los estados, las transiciones y la pila.
