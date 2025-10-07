using prueba01_software_barragan_bonilla.Figures;
using prueba01_software_barragan_bonilla.Interfaces;
using prueba01_software_barragan_bonilla.Services;

namespace prueba01_software_barragan_bonilla;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("═══════════════════════════════════════════════════════");
        Console.WriteLine("          CALCULADORA DE FIGURAS GEOMÉTRICAS");
        Console.WriteLine("═══════════════════════════════════════════════════════");
        Console.WriteLine();

        // Figuras 2D
        Console.WriteLine("FIGURAS PLANAS (2D):");
        Console.WriteLine("─────────────────────────");
        
        IAreaCalculable circle = new BGBPCircle(5);
        Console.WriteLine($"   Círculo (radio: 5)");
        Console.WriteLine($"   ├─ Área: {BGBPFigureCalculator.calculateArea(circle):F2} unidades²");
        Console.WriteLine();

        IAreaCalculable square = new BGBPSquare(4.0);
        Console.WriteLine($"   Cuadrado (lado: 4)");
        Console.WriteLine($"   ├─ Área: {BGBPFigureCalculator.calculateArea(square):F2} unidades²");
        Console.WriteLine();

        // Figuras 3D
        Console.WriteLine("FIGURAS ESFÉRICAS/VOLUMÉTRICAS (3D):");
        Console.WriteLine("─────────────────────────────────────────");
        
        BGBPSphere sphere = new BGBPSphere(3);
        Console.WriteLine($"   Esfera (radio: 3)");
        Console.WriteLine($"   ├─ Área superficial: {BGBPFigureCalculator.calculateArea(sphere):F2} unidades²");
        Console.WriteLine($"   └─ Volumen: {BGBPFigureCalculator.calculateVolume(sphere):F2} unidades³");
        Console.WriteLine();

        BGBPCube cube = new BGBPCube(2);
        Console.WriteLine($"   Cubo (lado: 2)");
        Console.WriteLine($"   ├─ Área superficial: {BGBPFigureCalculator.calculateArea(cube):F2} unidades²");
        Console.WriteLine($"   └─ Volumen: {BGBPFigureCalculator.calculateVolume(cube):F2} unidades³");
        
        Console.WriteLine();
        Console.WriteLine("═══════════════════════════════════════════════════════");
        Console.WriteLine("           Cálculos completados exitosamente");
        Console.WriteLine("═══════════════════════════════════════════════════════");
    }
}
