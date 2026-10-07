using System;
using System.Security.Cryptography;

namespace ProyectoIndividual.Logica
{
    public static class SeguridadClave
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 10000;

        public static string HashearClave(string clavePlana)
        {
            if (string.IsNullOrEmpty(clavePlana))
                throw new ArgumentNullException(nameof(clavePlana));

            byte[] salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(clavePlana, salt, Iterations))
            {
                byte[] key = pbkdf2.GetBytes(KeySize);
                return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
            }
        }

        public static string HashPassword(string clavePlana) => HashearClave(clavePlana);

        public static bool VerificarClave(string claveIngresada, string claveAlmacenada)
        {
            if (string.IsNullOrEmpty(claveIngresada) || string.IsNullOrEmpty(claveAlmacenada))
                return false;

            // Formato PBKDF2 seguro
            if (claveAlmacenada.StartsWith("PBKDF2$"))
            {
                var partes = claveAlmacenada.Split('$');
                if (partes.Length != 4)
                    return false;

                if (!int.TryParse(partes[1], out int iteraciones))
                    return false;

                byte[] salt = Convert.FromBase64String(partes[2]);
                byte[] keyEsperada = Convert.FromBase64String(partes[3]);

                using (var pbkdf2 = new Rfc2898DeriveBytes(claveIngresada, salt, iteraciones))
                {
                    byte[] keyCalculada = pbkdf2.GetBytes(keyEsperada.Length);
                    return CompararTiempoConstante(keyCalculada, keyEsperada);
                }
            }

            // Compatibilidad hacia atrás: clave en texto plano heredada
            return claveIngresada == claveAlmacenada;
        }

        public static bool RequiereActualizacion(string claveAlmacenada)
        {
            if (string.IsNullOrEmpty(claveAlmacenada))
                return false;

            return !claveAlmacenada.StartsWith("PBKDF2$");
        }

        private static bool CompararTiempoConstante(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
