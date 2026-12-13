using Aplikasi.Services;

namespace Aplikasi;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Masa hidup penyimpanan mengikuti masa hidup aplikasi.
        using var penyimpanan = new PenyimpananJson();
        Application.Run(new FormUtama(penyimpanan));
    }
}
