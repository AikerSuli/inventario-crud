using InventarioPruebas.Paginas;
using InventarioPruebas.Soporte;

namespace InventarioPruebas.Pruebas;

[TestFixture]
public class HU05_EliminarProductoPruebas : PruebaBase
{
    protected override string HistoriaUsuario => "HU-05 · Eliminar producto";

    [Test]
    [Category("Camino feliz")]
    [Description("Al confirmar la eliminación, el producto desaparece de la tabla")]
    public void CP13_EliminarConConfirmacion()
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        inventario.Eliminar(2, true);

        Assert.That(inventario.ObtenerMensaje(), Is.EqualTo("Producto eliminado correctamente"));
        Assert.That(inventario.ObtenerNombres(), Is.EqualTo(new[] { "Teclado", "Monitor" }));
    }

    [Test]
    [Category("Negativa")]
    [Description("Si se cancela la confirmación, el producto no se elimina")]
    public void CP14_CancelarEliminacion()
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        inventario.Eliminar(2, false);

        Assert.That(inventario.ContarProductos(), Is.EqualTo(3));
        Assert.That(inventario.ObtenerNombres(), Does.Contain("Mouse"));
    }

    [Test]
    [Category("Límites")]
    [Description("Eliminar el primer y el último producto de la lista (extremos de la tabla)")]
    public void CP15_EliminarPrimeroYUltimo()
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        inventario.Eliminar(1, true);
        inventario.Eliminar(3, true);

        Assert.That(inventario.ObtenerNombres(), Is.EqualTo(new[] { "Mouse" }));
    }
}
