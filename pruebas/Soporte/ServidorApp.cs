using System.Diagnostics;

namespace InventarioPruebas.Soporte;

// Inicia y detiene la aplicación web (Node.js) para cada prueba.
// Así cada prueba empieza con los mismos 3 productos iniciales.
public static class ServidorApp
{
    public const int Puerto = 3100;
    public static string Url => $"http://localhost:{Puerto}";

    private static Process? proceso;

    public static void Iniciar()
    {
        var info = new ProcessStartInfo("node", "index.js")
        {
            WorkingDirectory = Rutas.App,
            UseShellExecute = false
        };
        info.Environment["PORT"] = Puerto.ToString();

        proceso = Process.Start(info);
        EsperarQueResponda();
    }

    public static void Detener()
    {
        if (proceso != null && !proceso.HasExited)
        {
            proceso.Kill(true);
            proceso.WaitForExit();
        }
        proceso = null;
    }

    private static void EsperarQueResponda()
    {
        using var http = new HttpClient();
        for (int intento = 0; intento < 50; intento++)
        {
            try
            {
                if (http.GetAsync(Url + "/productos").Result.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch (AggregateException)
            {
                // El servidor todavía está arrancando
            }
            Thread.Sleep(200);
        }
        throw new Exception("La aplicación no respondió. ¿Ejecutaste 'npm install' en la raíz del repositorio?");
    }
}
