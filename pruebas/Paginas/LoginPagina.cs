using InventarioPruebas.Soporte;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace InventarioPruebas.Paginas;

// Page Object de la página de inicio de sesión (login.html)
public class LoginPagina
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait espera;

    private readonly By campoUsuario = By.Id("usuario");
    private readonly By campoClave = By.Id("clave");
    private readonly By botonIngresar = By.Id("btnIngresar");
    private readonly By mensaje = By.Id("mensaje");

    public LoginPagina(IWebDriver driver)
    {
        this.driver = driver;
        espera = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public void Abrir()
    {
        driver.Navigate().GoToUrl(ServidorApp.Url + "/login.html");
    }

    public void IniciarSesion(string usuario, string clave)
    {
        Escribir(campoUsuario, usuario);
        Escribir(campoClave, clave);
        driver.FindElement(botonIngresar).Click();
    }

    // Espera a que aparezca el mensaje de error y devuelve su texto
    public string ObtenerMensaje()
    {
        return espera.Until(d =>
        {
            var texto = d.FindElement(mensaje).Text;
            return texto != "" ? texto : null;
        });
    }

    // Espera hasta estar en la página de login (por ejemplo, después de una redirección)
    public bool EstaEnLogin()
    {
        try
        {
            return espera.Until(d => d.Url.Contains("login.html"));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    private void Escribir(By campo, string texto)
    {
        var elemento = driver.FindElement(campo);
        elemento.Clear();
        elemento.SendKeys(texto);
    }
}
