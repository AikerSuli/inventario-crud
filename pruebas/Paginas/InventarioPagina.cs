using InventarioPruebas.Soporte;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace InventarioPruebas.Paginas;

// Page Object de la página del inventario (index.html)
public class InventarioPagina
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait espera;

    private readonly By bienvenida = By.Id("bienvenida");
    private readonly By campoNombre = By.Id("nombre");
    private readonly By campoPrecio = By.Id("precio");
    private readonly By campoStock = By.Id("stock");
    private readonly By botonGuardar = By.Id("btnGuardar");
    private readonly By mensaje = By.Id("mensaje");
    private readonly By filas = By.CssSelector("#tabla tr[id^='fila-']");
    private readonly By sinProductos = By.Id("sinProductos");

    public InventarioPagina(IWebDriver driver)
    {
        this.driver = driver;
        espera = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
    }

    public void Abrir()
    {
        driver.Navigate().GoToUrl(ServidorApp.Url + "/index.html");
    }

    // Inicia sesión con el usuario de prueba y espera a que cargue la tabla
    public void IngresarComoAdmin()
    {
        var login = new LoginPagina(driver);
        login.Abrir();
        login.IniciarSesion("admin", "Admin123");
        EsperarTabla();
    }

    public string ObtenerBienvenida()
    {
        return espera.Until(d =>
        {
            var texto = d.FindElement(bienvenida).Text;
            return texto != "" ? texto : null;
        });
    }

    // Espera a que la tabla termine de cargar (con productos o con el aviso de lista vacía)
    public void EsperarTabla()
    {
        espera.Until(d => d.FindElements(filas).Count > 0 || d.FindElements(sinProductos).Count > 0);
    }

    public List<string> ObtenerNombres()
    {
        return driver.FindElements(filas)
                     .Select(fila => fila.FindElements(By.TagName("td"))[1].Text)
                     .ToList();
    }

    public int ContarProductos()
    {
        return driver.FindElements(filas).Count;
    }

    public string ObtenerStock(int id)
    {
        return driver.FindElement(By.Id("fila-" + id)).FindElements(By.TagName("td"))[3].Text;
    }

    public bool MuestraListaVacia()
    {
        return driver.FindElements(sinProductos).Count > 0;
    }

    public void LlenarFormulario(string nombre, string precio, string stock)
    {
        Escribir(campoNombre, nombre);
        Escribir(campoPrecio, precio);
        Escribir(campoStock, stock);
    }

    public void Guardar()
    {
        driver.FindElement(botonGuardar).Click();
    }

    public void CrearProducto(string nombre, string precio, string stock)
    {
        LlenarFormulario(nombre, precio, stock);
        Guardar();
    }

    // Pulsa "Editar" en la fila del producto (carga sus datos en el formulario)
    public void Editar(int id)
    {
        driver.FindElement(By.CssSelector($"#fila-{id} .btn-editar")).Click();
    }

    // Pulsa "Eliminar" y acepta o cancela la confirmación
    public void Eliminar(int id, bool confirmar)
    {
        driver.FindElement(By.CssSelector($"#fila-{id} .btn-eliminar")).Click();

        var alerta = espera.Until(d =>
        {
            try { return d.SwitchTo().Alert(); }
            catch (NoAlertPresentException) { return null; }
        });

        if (confirmar)
        {
            alerta.Accept();
            espera.Until(d => d.FindElements(By.Id("fila-" + id)).Count == 0);
        }
        else
        {
            alerta.Dismiss();
        }
    }

    // Espera a que aparezca el mensaje y devuelve su texto
    public string ObtenerMensaje()
    {
        return espera.Until(d =>
        {
            var texto = d.FindElement(mensaje).Text;
            return texto != "" ? texto : null;
        });
    }

    // Espera a que el stock de un producto cambie al valor indicado
    public void EsperarStock(int id, string stock)
    {
        espera.Until(d => ObtenerStock(id) == stock);
    }

    // Espera a que la tabla tenga la cantidad de productos indicada
    public void EsperarCantidad(int cantidad)
    {
        espera.Until(d => d.FindElements(filas).Count == cantidad);
    }

    private void Escribir(By campo, string texto)
    {
        var elemento = driver.FindElement(campo);
        elemento.Clear();
        elemento.SendKeys(texto);
    }
}
