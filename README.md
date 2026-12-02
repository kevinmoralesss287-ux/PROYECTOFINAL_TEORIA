# Proyecto Final: Simulador de Autómata de Pila (PDA)
### Palíndromos con número par de símbolos en el alfabeto $\Sigma = \{a, b\}$

**Universidad Autónoma de Yucatán (UADY)**  
**Facultad de Matemáticas**  
*Licenciatura en Ciencias de la Computación / Licenciatura en Ingeniería de Software / Licenciatura en Ingeniería en Computación*  
**Materia:** Teoría de la Computación (Agosto – Diciembre 2026)  

---

## 📌 Descripción del Proyecto

El proyecto consiste en una **simulación interactiva y gráfica** del Autómata de Pila (Pushdown Automaton) para el reconocimiento del lenguaje formal:

$$L = \{ w w^R \mid w \in \{a, b\}^* \}$$

correspondiente a todas las palabras del alfabeto $\{a, b\}$ que son palíndromos de **longitud par** ($2n$).

### Definición Formal del Autómata $M$
$$M = (Q, \Sigma, \Gamma, \delta, s, \varepsilon, F)$$
- **Estados:** $Q = \{s, f\}$
- **Alfabeto de entrada:** $\Sigma = \{a, b\}$
- **Alfabeto de pila:** $\Gamma = \{a, b\}$
- **Estado inicial:** $s$
- **Estados finales de aceptación:** $F = \{f\}$
- **Función de transición $\delta$:**
  1. $\delta(s, a, \varepsilon) = \{(s, a)\}$ *(Lee $a$, no desapila, apila $a$)*
  2. $\delta(s, b, \varepsilon) = \{(s, b)\}$ *(Lee $b$, no desapila, apila $b$)*
  3. $\delta(s, \varepsilon, \varepsilon) = \{(f, \varepsilon)\}$ *(Punto medio: transición espontánea a $f$)*
  4. $\delta(f, b, b) = \{(f, \varepsilon)\}$ *(Lee $b$, coincide con tope $b$, desapila $b$)*
  5. $\delta(f, a, a) = \{(f, \varepsilon)\}$ *(Lee $a$, coincide con tope $a$, desapila $a$)*

### Criterio de Aceptación
Una cadena es **aceptada** si y sólo si:
1. Toda la cadena de entrada es leída en su totalidad (por leer = $\varepsilon$).
2. La pila queda completamente vacía (pila = $\varepsilon$).
3. El autómata finaliza en el estado de aceptación $f$.

---

## 🚀 Archivo Totalmente Ejecutable

Cumpliendo estrictamente con los lineamientos de evaluación:
> *"La entrega se realizará mediante un archivo comprimido (*.ZIP) conteniendo además del código fuente del programa, un **ARCHIVO TOTALMENTE EJECUTABLE**, es decir, un archivo del programa que se pueda ejecutar sin requerir tener instalado el lenguaje de programación utilizado para su desarrollo..."*

- **Archivo ejecutable:** `SimuladorAutomataPila.exe` (ubicado en la raíz).
- **Compatibilidad:** Windows 7, 8, 10 y 11.
- **Instalación requerida:** **Ninguna.** Doble clic directo para abrir y ejecutar.

---

## 🖥️ Características de la Interfaz

1. **Diagrama Formal del Autómata:**
   - Renderizado gráfico fiel al diagrama oficial con los estados $s$ y $f$ (doble círculo).
   - Resaltado en tiempo real del estado activo y de la transición ejecutada.
2. **Visualizador de la Pila:**
   - Representación gráfica de los símbolos apilados y puntero al **TOPE** de la pila.
3. **Tabla Dinámica de Reconocimiento:**
   - Columnas requeridas: **Estado**, **Por leer** y **Pila**, además de **Paso**, **Transición** y **Acción / Descripción**.
   - Resaltado y avance interactivo.
4. **Mensaje de Resultado Prominente:**
   - **`✔ CADENA ACEPTADA`** en verde brillante con explicación detallada.
   - **`✖ CADENA RECHAZADA`** en rojo brillante con diagnóstico del fallo (longitud impar, discrepancia de caracteres, símbolos fuera de $\{a, b\}$, etc.).
5. **Control de Simulación:**
   - Modo automático con velocidad regulable (`Normal`, `Lenta`, `Rápida`).
   - Modo **Paso a Paso** con `<Enter>`.
   - Botones rápidos para ingresar `a`, `b`, `ε`.
   - Menú de ejemplos precargados válidos e inválidos.
   - Opción para evaluar una **Nueva Cadena** en cualquier momento.
   - Opción **Salir** disponible en todo momento (`X` o `Esc`).

---

## 📁 Estructura del Repositorio

```text
PROYECTOFINAL_TEORIA/
├── SimuladorAutomataPila.exe      # Archivo TOTALMENTE EJECUTABLE autónomo
├── build.bat                      # Script para compilar el código fuente con csc.exe
├── INTEGRANTES.txt                # Datos de los integrantes del equipo (requerido)
├── LEAME.txt                      # Guía rápida en texto plano
├── README.md                      # Documentación completa del proyecto
├── src/
│   ├── AutomataSimulator.cs       # Lógica matemática del autómata de pila
│   ├── AutomatonRenderer.cs       # Motor gráfico GDI+ para diagrama y pila
│   ├── MainForm.cs                # Formulario principal, eventos y controles
│   └── Program.cs                 # Punto de entrada de la aplicación
└── tests/
    └── TestRunner.cs              # Batería de pruebas unitarias automatizadas
```

---

## 🛠️ Recompilación desde Código Fuente

Si se desea recompilar el ejecutable:
```cmd
build.bat
```
El script utiliza el compilador nativo de Windows (`csc.exe`) y produce de nuevo el archivo `SimuladorAutomataPila.exe`.

---

## 👥 Integrantes del Equipo (3er Semestre — Licenciatura en Ingeniería de Software, LIS)

1. **Azul Anelliese Gonzales Cardeña**
2. **Emilio Arellano**
3. **Felipe de Jesus Pacheco Cervantes**
4. **Kevin Enrique Morales Bautista**

Consultar también [`INTEGRANTES.txt`](file:///c:/Users/Kevin/.gemini/antigravity/scratch/PROYECTOFINAL_TEORIA/INTEGRANTES.txt).
