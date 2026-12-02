using AventStack.ExtentReports;
using AventStack.ExtentReports.Model;
using System.Globalization;
using System.Text;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace InventarioPruebas.Soporte;

// Clase base de todas las pruebas:
// antes de cada prueba inicia la app y el navegador;
// después toma la captura de pantalla y registra el resultado en el reporte.
public abstract class PruebaBase
{
    protected IWebDriver driver = null!;
    private ExtentTest prueba = null!;

    // Cada clase de pruebas indica a qué historia de usuario pertenece
    protected abstract string HistoriaUsuario { get; }

    [SetUp]
    public void Preparar()
    {
        var test = TestContext.CurrentContext.Test;
        var descripcion = test.Properties.Get("Description")?.ToString() ?? "";
        var tipo = test.Properties.Get("Category")?.ToString() ?? "Sin tipo";

        prueba = Reporte.CrearPrueba(HistoriaUsuario, test.Name, descripcion, tipo);

        ServidorApp.Iniciar();
        driver = Navegador.Crear();
    }

    [TearDown]
    public void Finalizar()
    {
        var resultado = TestContext.CurrentContext.Result;

        Media? captura = null;
        try
        {
            var archivo = TomarCaptura();
            captura = MediaEntityBuilder.CreateScreenCaptureFromPath("capturas/" + archivo).Build();
        }
        catch (WebDriverException)
        {
            // Si el navegador no permite tomar la captura, se registra el resultado sin imagen
        }

        if (resultado.Outcome.Status == TestStatus.Passed)
        {
            prueba.Pass("La prueba pasó correctamente.", captura);
        }
        else
        {
            prueba.Fail("La prueba falló: " + resultado.Message, captura);
        }

        driver?.Quit();
        driver?.Dispose();
        ServidorApp.Detener();
    }

    private string TomarCaptura()
    {
        // El archivo se llama como la prueba, pero sin tildes, espacios ni símbolos
        var nombre = TestContext.CurrentContext.Test.Name.Normalize(NormalizationForm.FormD);
        var archivo = new string(nombre
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .Select(c => char.IsAsciiLetterOrDigit(c) || c == '-' || c == '.' ? c : '_')
            .ToArray()) + ".png";
        ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(Path.Combine(Rutas.Capturas, archivo));
        return archivo;
    }
}
