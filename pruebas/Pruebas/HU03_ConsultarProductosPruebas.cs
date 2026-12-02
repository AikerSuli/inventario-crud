using InventarioPruebas.Paginas;
using InventarioPruebas.Soporte;

namespace InventarioPruebas.Pruebas;

[TestFixture]
public class HU03_ConsultarProductosPruebas : PruebaBase
{
    protected override string HistoriaUsuario => "HU-03 · Consultar productos";

    [Test]
    [Category("Camino feliz")]
    [Description("Al iniciar sesión se ven los productos registrados")]
    public void CP07_VerListaDeProductos()
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        Assert.That(inventario.ObtenerNombres(), Is.EqualTo(new[] { "Teclado", "Mouse", "Monitor" }));
    }

    [Test]
    [Category("Negativa")]
    [Description("Sin iniciar sesión no se puede ver el inventario: redirige al login")]
    public void CP08_EntrarSinIniciarSesion()
    {
        var inventario = new InventarioPagina(driver);
        inventario.Abrir();

        var login = new LoginPagina(driver);
        Assert.That(login.EstaEnLogin(), Is.True);
    }

    [Test]
    [Category("Límites")]
    [Description("Con 0 productos (límite inferior) se muestra el aviso de lista vacía")]
    public void CP09_ListaVacia()
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        inventario.Eliminar(1, true);
        inventario.Eliminar(2, true);
        inventario.Eliminar(3, true);
        inventario.EsperarTabla();

        Assert.That(inventario.MuestraListaVacia(), Is.True);
        Assert.That(inventario.ContarProductos(), Is.EqualTo(0));
    }
}
