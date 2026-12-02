namespace InventarioPruebas.Soporte;

// Rutas de las carpetas del proyecto
public static class Rutas
{
    // Carpeta raíz del repositorio (donde están index.js y la carpeta public de la app)
    public static string Raiz { get; } = BuscarRaiz();

    public static string App => Raiz;
    public static string Reportes => Path.Combine(Raiz, "reportes");
    public static string Capturas => Path.Combine(Reportes, "capturas");

    private static string BuscarRaiz()
    {
        var carpeta = new DirectoryInfo(AppContext.BaseDirectory);
        while (carpeta != null)
        {
            if (File.Exists(Path.Combine(carpeta.FullName, "index.js")) &&
                File.Exists(Path.Combine(carpeta.FullName, "public", "login.html")))
            {
                return carpeta.FullName;
            }
            carpeta = carpeta.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró la carpeta de la aplicación (index.js).");
    }
}
