
using Aplikasi.Services;
using Logika;

namespace Aplikasi;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            var bankSoal = BankSoal.Muat();

            using var penyimpanan = new PenyimpananJson();

            var waktu = new WaktuSistem();

            var pengelola = new PengelolaLatihan(
                bankSoal,
                penyimpanan,
                waktu);

            Application.Run(new FormUtama(pengelola));
        }
        catch (Exception ex) when (
            ex is InvalidDataException ||
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is PenyimpananProgresException)
        {
            MessageBox.Show(
                ex.Message,
                "AljaLearn tidak dapat dimulai",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
