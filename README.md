# Simulador de Autómata de Pila — Palíndromos Pares

Proyecto final de la asignatura **Teoría de la Computación** (Agosto – Diciembre 2026).  
**Universidad Autónoma de Yucatán (UADY)** — Facultad de Matemáticas  
**Licenciatura en Ingeniería de Software (LIS)**, 3er Semestre.

---

## Descripción

El programa simula de forma gráfica e interactiva el funcionamiento de un Autómata de Pila (AP) no determinista diseñado para reconocer el lenguaje de los palíndromos con número par de símbolos sobre el alfabeto $\Sigma = \{a, b\}$:

$$L = \{ w w^R \mid w \in \{a, b\}^* \}$$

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

---

## Ejecutable autónomo

En la raíz del repositorio se incluye el archivo **`SimuladorAutomataPila.exe`**, compilado de forma nativa para Windows mediante C# (.NET Framework 4). No requiere instalar compiladores, intérpretes ni librerías externas para ejecutarse.

---

## Funcionamiento de la interfaz

![Vista del simulador](capturas/screenshot_midstep.png)

La pantalla está dividida en cuatro bloques principales:

1. **Prepara la cadena:** Campo de entrada para la palabra $w$, botones rápidos para insertar `a`, `b` y `ε`, barra de progreso, selector de velocidad (`Lenta`, `Normal`, `Rápida`), botón `Iniciar simulación` / `Pausar`, `Nueva cadena` y controles `← Anterior` / `Siguiente paso →`.
2. **Sigue la ejecución:** Tabla dinámica con las columnas `Estado`, `Por leer`, `Pila`, `Transición` (numeradas del 1 al 5) y `Detalle` de la operación realizada, además de una nota descriptiva del paso actual.
3. **Visualiza el autómata:** Diagrama de estados con `s` (estado de carga) y `f` (estado de aceptación), resaltado en vivo del estado activo y la transición ejecutada.
4. **Mira la pila:** Representación gráfica de la pila LIFO con indicador de la cima de pila y contador de elementos.

En la parte inferior se muestra el resultado final (**ACEPTADA** o **RECHAZADA**) junto con la descripción instantánea y el motivo del resultado.

### Atajos de teclado
- `Enter`: Iniciar simulación o avanzar al siguiente paso.
- `Flecha izquierda (←)`: Retroceder al paso anterior.
- `Esc` o `X` (fuera del cuadro de texto): Salir del simulador.

---

## Estructura del proyecto

```text
PROYECTOFINAL_TEORIA/
├── SimuladorAutomataPila.exe   # Ejecutable autónomo para Windows
├── build.bat                   # Script de compilación con csc.exe
├── INTEGRANTES.txt             # Lista de integrantes del equipo
├── LEAME.txt                   # Guía rápida en texto plano
├── README.md                   # Documentación del proyecto
├── capturas/                   # Capturas de pantalla de la aplicación
├── src/
│   ├── AutomataSimulator.cs    # Lógica del autómata y generación de traza
│   ├── AutomatonRenderer.cs    # Renderizado GDI+ del diagrama y la pila
│   ├── MainForm.cs             # Interfaz gráfica y manejo de eventos
│   └── Program.cs              # Punto de entrada
└── tests/
    ├── TestRunner.cs           # Pruebas unitarias básicas
    └── StressTestOneMillion.cs # Prueba de estrés con más de 1,000,000 de cadenas
```

### Compilación manual

Para generar nuevamente el ejecutable desde Windows, basta con ejecutar:

```cmd
build.bat
```

---

## Integrantes del equipo

**3er Semestre — Licenciatura en Ingeniería de Software (LIS)**

- Azul Anelliese Gonzales Cardeña
- Emilio Arellano
- Felipe de Jesus Pacheco Cervantes
- Kevin Enrique Morales Bautista

Información completa en [INTEGRANTES.txt](INTEGRANTES.txt).
