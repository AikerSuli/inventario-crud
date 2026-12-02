using InventarioPruebas.Soporte;

// Se ejecuta una vez antes y una vez después de TODAS las pruebas
[SetUpFixture]
public class ConfiguracionGeneral
{
    [OneTimeSetUp]
    public void AntesDeTodo()
    {
        Reporte.Iniciar();
    }

    [OneTimeTearDown]
    public void DespuesDeTodo()
    {
        Reporte.Guardar();
    }
}
