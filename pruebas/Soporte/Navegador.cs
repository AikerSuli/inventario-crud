using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace InventarioPruebas.Soporte;

// Crea el navegador Chrome que usa Selenium
public static class Navegador
{
    public static IWebDriver Crear()
    {
        var opciones = new ChromeOptions();

        // Sin ventana (headless), salvo que se pida verlo con HEADLESS=false
        if (Environment.GetEnvironmentVariable("HEADLESS") != "false")
        {
            opciones.AddArgument("--headless=new");
        }
        opciones.AddArgument("--window-size=1280,900");
        opciones.AddArgument("--no-sandbox");
        opciones.AddArgument("--disable-dev-shm-usage");

        // Si se indica un chromedriver específico se usa ese;
        // si no, Selenium Manager descarga el que corresponde a tu Chrome
        var rutaDriver = Environment.GetEnvironmentVariable("CHROMEDRIVER_PATH");
        if (!string.IsNullOrEmpty(rutaDriver))
        {
            var servicio = ChromeDriverService.CreateDefaultService(
                Path.GetDirectoryName(rutaDriver), Path.GetFileName(rutaDriver));
            return new ChromeDriver(servicio, opciones);
        }
        return new ChromeDriver(opciones);
    }
}
