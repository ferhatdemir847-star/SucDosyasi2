using System.Security.Cryptography;

namespace SucDosyasi;

public static class SifreGuvenligi
{
    private const int Tur = 600_000;
    public static string Ozetle(string sifre)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(sifre, salt, Tur, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256:{Tur}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }
    public static bool Dogrula(string sifre, string kayit)
    {
        try
        {
            string[] p = kayit.Split(':');
            if (p.Length != 4 || p[0] != "pbkdf2-sha256" ||
                !int.TryParse(p[1], out int tur) || tur < 100_000 || tur > 2_000_000) return false;
            byte[] salt = Convert.FromBase64String(p[2]);
            byte[] beklenen = Convert.FromBase64String(p[3]);
            if (salt.Length != 16 || beklenen.Length != 32) return false;
            byte[] gercek = Rfc2898DeriveBytes.Pbkdf2(sifre, salt, tur, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(gercek, beklenen);
        }
        catch (FormatException) { return false; }
    }
}
