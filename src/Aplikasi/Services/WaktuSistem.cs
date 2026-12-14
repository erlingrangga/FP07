
using Logika;

namespace Aplikasi.Services;

/// <summary>
/// Mengambil waktu lokal dari sistem.
/// </summary>
public sealed class WaktuSistem : IWaktu
{
    public DateTime Sekarang => DateTime.Now;
}
