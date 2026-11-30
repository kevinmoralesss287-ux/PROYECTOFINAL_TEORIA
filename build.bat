@echo off
echo ==========================================================
echo Compilando Simulador del Automata de Pila (UADY)
echo ==========================================================
set CSC="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

%CSC% /target:winexe /optimize+ /out:SimuladorAutomataPila.exe /reference:System.dll,System.Drawing.dll,System.Windows.Forms.dll,System.Data.dll src\AutomataSimulator.cs src\AutomatonRenderer.cs src\MainForm.cs src\Program.cs

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ==========================================================
    echo [EXITO] Compilacion completada con exito.
    echo Se ha generado: SimuladorAutomataPila.exe
    echo ==========================================================
) else (
    echo.
    echo [ERROR] Hubo un error durante la compilacion.
)
