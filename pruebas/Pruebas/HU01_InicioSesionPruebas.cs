using InventarioPruebas.Paginas;
using InventarioPruebas.Soporte;

namespace InventarioPruebas.Pruebas;

[TestFixture]
public class HU01_InicioSesionPruebas : PruebaBase
{
    protected override string HistoriaUsuario => "HU-01 · Inicio de sesión";

    [Test]
    [Category("Camino feliz")]
    [Description("Con usuario y contraseña correctos se entra al inventario")]
    public void CP01_LoginCorrecto()
    {
        var login = new LoginPagina(driver);
        login.Abrir();
        login.IniciarSesion("admin", "Admin123");

        var inventario = new InventarioPagina(driver);
        Assert.That(inventario.ObtenerBienvenida(), Is.EqualTo("Bienvenido, admin"));
        Assert.That(driver.Url, Does.Contain("index.html"));
    }

    [Test]
    [Category("Negativa")]
    [Description("Con una contraseña incorrecta se muestra un error y no se entra")]
    public void CP02_ClaveIncorrecta()
    {
        var login = new LoginPagina(driver);
        login.Abrir();
        login.IniciarSesion("admin", "Clave999");

        Assert.That(login.ObtenerMensaje(), Is.EqualTo("Usuario o contraseña incorrectos"));
        Assert.That(login.EstaEnLogin(), Is.True);
    }

    // Límites: usuario de 3 a 20 caracteres y contraseña de 6 a 20 caracteres
    [TestCase("ad", "Admin123", "El usuario debe tener entre 3 y 20 caracteres",
        Category = "Límites", TestName = "CP03a_Usuario de 2 caracteres (bajo el mínimo)")]
    [TestCase("adm", "Admin123", "Usuario o contraseña incorrectos",
        Category = "Límites", TestName = "CP03b_Usuario de 3 caracteres (mínimo permitido)")]
    [TestCase("administradorprincipa", "Admin123", "El usuario debe tener entre 3 y 20 caracteres",
        Category = "Límites", TestName = "CP03c_Usuario de 21 caracteres (sobre el máximo)")]
    [TestCase("admin", "Admin", "La contraseña debe tener entre 6 y 20 caracteres",
        Category = "Límites", TestName = "CP03d_Contraseña de 5 caracteres (bajo el mínimo)")]
    [TestCase("admin", "Admin1", "Usuario o contraseña incorrectos",
        Category = "Límites", TestName = "CP03e_Contraseña de 6 caracteres (mínimo permitido)")]
    [TestCase("admin", "Admin123Admin123Admin", "La contraseña debe tener entre 6 y 20 caracteres",
        Category = "Límites", TestName = "CP03f_Contraseña de 21 caracteres (sobre el máximo)")]
    public void CP03_LimitesDeLongitud(string usuario, string clave, string mensajeEsperado)
    {
        var login = new LoginPagina(driver);
        login.Abrir();
        login.IniciarSesion(usuario, clave);

        Assert.That(login.ObtenerMensaje(), Is.EqualTo(mensajeEsperado));
        Assert.That(login.EstaEnLogin(), Is.True);
    }
}
