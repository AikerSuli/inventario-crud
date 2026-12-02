using InventarioPruebas.Paginas;
using InventarioPruebas.Soporte;

namespace InventarioPruebas.Pruebas;

[TestFixture]
public class HU04_EditarProductoPruebas : PruebaBase
{
    protected override string HistoriaUsuario => "HU-04 · Editar producto";

    private const string Actualizado = "Producto actualizado correctamente";

    [Test]
    [Category("Camino feliz")]
    [Description("Editar el stock de un producto actualiza la tabla")]
    public void CP10_EditarStock()
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        inventario.Editar(1);
        inventario.LlenarFormulario("Teclado", "25", "50");
        inventario.Guardar();

        Assert.That(inventario.ObtenerMensaje(), Is.EqualTo(Actualizado));
        inventario.EsperarStock(1, "50");
        Assert.That(inventario.ObtenerStock(1), Is.EqualTo("50"));
    }

    [Test]
    [Category("Negativa")]
    [Description("Dejar el nombre vacío muestra un error y el producto no cambia")]
    public void CP11_NombreVacio()
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        inventario.Editar(1);
        inventario.LlenarFormulario("", "25", "10");
        inventario.Guardar();

        Assert.That(inventario.ObtenerMensaje(), Is.EqualTo("Todos los campos son obligatorios"));
        Assert.That(inventario.ObtenerNombres(), Does.Contain("Teclado"));
    }

    // Límites: el stock debe ser un número entero de 0 a 10000
    [TestCase("-1", "El stock debe ser un número entero entre 0 y 10000",
        Category = "Límites", TestName = "CP12a_Stock -1 (bajo el mínimo)")]
    [TestCase("0", Actualizado,
        Category = "Límites", TestName = "CP12b_Stock 0 (mínimo permitido)")]
    [TestCase("10000", Actualizado,
        Category = "Límites", TestName = "CP12c_Stock 10000 (máximo permitido)")]
    [TestCase("10001", "El stock debe ser un número entero entre 0 y 10000",
        Category = "Límites", TestName = "CP12d_Stock 10001 (sobre el máximo)")]
    public void CP12_LimitesDeStock(string stock, string mensajeEsperado)
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        inventario.Editar(1);
        inventario.LlenarFormulario("Teclado", "25", stock);
        inventario.Guardar();

        Assert.That(inventario.ObtenerMensaje(), Is.EqualTo(mensajeEsperado));
        if (mensajeEsperado == Actualizado)
        {
            inventario.EsperarStock(1, stock);
        }
        Assert.That(inventario.ObtenerStock(1), Is.EqualTo(mensajeEsperado == Actualizado ? stock : "10"));
    }
}
