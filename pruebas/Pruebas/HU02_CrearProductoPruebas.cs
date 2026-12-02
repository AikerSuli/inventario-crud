using InventarioPruebas.Paginas;
using InventarioPruebas.Soporte;

namespace InventarioPruebas.Pruebas;

[TestFixture]
public class HU02_CrearProductoPruebas : PruebaBase
{
    protected override string HistoriaUsuario => "HU-02 · Crear producto";

    private const string Creado = "Producto creado correctamente";

    [Test]
    [Category("Camino feliz")]
    [Description("Un producto con datos válidos se agrega a la tabla")]
    public void CP04_CrearProductoValido()
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        inventario.CrearProducto("Audífonos", "35.50", "8");

        Assert.That(inventario.ObtenerMensaje(), Is.EqualTo(Creado));
        inventario.EsperarCantidad(4);
        Assert.That(inventario.ObtenerNombres(), Does.Contain("Audífonos"));
    }

    [Test]
    [Category("Negativa")]
    [Description("Con el formulario vacío se muestra un error y no se crea nada")]
    public void CP05_CamposVacios()
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        inventario.Guardar();

        Assert.That(inventario.ObtenerMensaje(), Is.EqualTo("Todos los campos son obligatorios"));
        Assert.That(inventario.ContarProductos(), Is.EqualTo(3));
    }

    // Límites: nombre de 2 a 50 caracteres y precio de 0.01 a 100000
    [TestCase(1, "10", "El nombre debe tener entre 2 y 50 caracteres",
        Category = "Límites", TestName = "CP06a_Nombre de 1 carácter (bajo el mínimo)")]
    [TestCase(2, "10", Creado,
        Category = "Límites", TestName = "CP06b_Nombre de 2 caracteres (mínimo permitido)")]
    [TestCase(50, "10", Creado,
        Category = "Límites", TestName = "CP06c_Nombre de 50 caracteres (máximo permitido)")]
    [TestCase(51, "10", "El nombre debe tener entre 2 y 50 caracteres",
        Category = "Límites", TestName = "CP06d_Nombre de 51 caracteres (sobre el máximo)")]
    [TestCase(8, "0", "El precio debe estar entre 0.01 y 100000",
        Category = "Límites", TestName = "CP06e_Precio 0 (bajo el mínimo)")]
    [TestCase(8, "0.01", Creado,
        Category = "Límites", TestName = "CP06f_Precio 0.01 (mínimo permitido)")]
    [TestCase(8, "100000", Creado,
        Category = "Límites", TestName = "CP06g_Precio 100000 (máximo permitido)")]
    [TestCase(8, "100000.01", "El precio debe estar entre 0.01 y 100000",
        Category = "Límites", TestName = "CP06h_Precio 100000.01 (sobre el máximo)")]
    public void CP06_LimitesNombreYPrecio(int largoNombre, string precio, string mensajeEsperado)
    {
        var inventario = new InventarioPagina(driver);
        inventario.IngresarComoAdmin();

        inventario.CrearProducto(Datos.TextoDeLargo(largoNombre), precio, "5");

        Assert.That(inventario.ObtenerMensaje(), Is.EqualTo(mensajeEsperado));
        if (mensajeEsperado == Creado)
        {
            inventario.EsperarCantidad(4);
        }
        Assert.That(inventario.ContarProductos(), Is.EqualTo(mensajeEsperado == Creado ? 4 : 3));
    }
}
