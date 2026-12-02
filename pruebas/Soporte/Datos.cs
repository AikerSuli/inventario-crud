namespace InventarioPruebas.Soporte;

// Datos de apoyo para las pruebas
public static class Datos
{
    // Devuelve un texto con la cantidad exacta de caracteres indicada (para pruebas de límites)
    public static string TextoDeLargo(int largo)
    {
        return string.Concat(Enumerable.Repeat("Producto", 10)).Substring(0, largo);
    }
}
