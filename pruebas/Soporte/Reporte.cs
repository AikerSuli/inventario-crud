using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace InventarioPruebas.Soporte;

// Genera el reporte HTML con los resultados (ExtentReports)
public static class Reporte
{
    private static ExtentReports? extent;
    private static readonly Dictionary<string, ExtentTest> historias = new();

    public static void Iniciar()
    {
        // Borra las capturas de la ejecución anterior
        if (Directory.Exists(Rutas.Capturas))
        {
            Directory.Delete(Rutas.Capturas, true);
        }
        Directory.CreateDirectory(Rutas.Capturas);

        var html = new ExtentSparkReporter(Path.Combine(Rutas.Reportes, "reporte.html"));
        html.Config.DocumentTitle = "Reporte de pruebas - Inventario CRUD";
        html.Config.ReportName = "Pruebas automatizadas con Selenium y C#";

        extent = new ExtentReports();
        extent.AttachReporter(html);
        extent.AddSystemInfo("Aplicación", "Inventario CRUD (Node.js + Express)");
        extent.AddSystemInfo("Herramientas", "Selenium WebDriver + NUnit + C#");
        extent.AddSystemInfo("Navegador", "Google Chrome");
    }

    // Crea la prueba dentro del grupo de su historia de usuario
    public static ExtentTest CrearPrueba(string historia, string nombre, string descripcion, string tipo)
    {
        if (!historias.TryGetValue(historia, out var grupo))
        {
            grupo = extent!.CreateTest(historia);
            historias[historia] = grupo;
        }
        var prueba = grupo.CreateNode(nombre, descripcion);
        prueba.AssignCategory(tipo);
        return prueba;
    }

    public static void Guardar()
    {
        extent?.Flush();
    }
}
