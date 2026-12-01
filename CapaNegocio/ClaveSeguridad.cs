using System;
using System.Security.Cryptography;
using System.Text;

namespace CapaNegocio
{
    /// <summary>
    /// Genera y verifica contraseñas con PBKDF2 (Rfc2898DeriveBytes, SHA-1).
    /// Formato almacenado: PBKDF2$&lt;iteraciones&gt;$&lt;saltBase64&gt;$&lt;hashBase64&gt;
    /// - Salt: 16 bytes aleatorios por contraseña.
    /// - Hash derivado: 32 bytes.
    /// - Iteraciones: 100000.
    /// Longitud máxima del valor: 83 caracteres (cabe en Clave VARCHAR(100)).
    /// La comparación se realiza en tiempo constante en todos los casos.
    /// Soporta, solo durante la transición, la verificación de valores legacy
    /// (texto plano sin prefijo PBKDF2$): devuelve EsLegacy = true y la
    /// migración se realiza en CapaNegocio SOLO tras un inicio de sesión correcto.
    /// </summary>
    public static class ClaveSeguridad
    {
        private const string Prefijo = "PBKDF2$";
        private const int Iteraciones = 100000;
        private const int LongitudSalt = 16;
        private const int LongitudHash = 32;

        // Limite de seguridad: un valor almacenado con un numero absurdo de
        // iteraciones se rechaza para evitar consumos excesivos (DoS) al
        // verificar un dato malformado.
        private const int IteracionesMaximas = 10000000;

        /// <summary>
        /// Genera el hash PBKDF2 (formato PBKDF2$...) de una contraseña.
        /// Lanza ArgumentException si la contraseña está vacía.
        /// </summary>
        public static string GenerarHash(string contrasena)
        {
            if (string.IsNullOrEmpty(contrasena))
                throw new ArgumentException("La contraseña no puede estar vacía.", "contrasena");

            byte[] salt = new byte[LongitudSalt];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(contrasena, salt, Iteraciones))
            {
                hash = pbkdf2.GetBytes(LongitudHash);
            }

            return Prefijo + Iteraciones + "$"
                 + Convert.ToBase64String(salt) + "$"
                 + Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Indica si un valor almacenado corresponde a un hash PBKDF2
        /// (comienza con el prefijo "PBKDF2$").
        /// </summary>
        public static bool EsHashPBKDF2(string claveAlmacenada)
        {
            return !string.IsNullOrEmpty(claveAlmacenada)
                && claveAlmacenada.StartsWith(Prefijo, StringComparison.Ordinal);
        }

        /// <summary>
        /// Verifica una contraseña contra el valor almacenado (hash PBKDF2 o
        /// valor legacy en texto plano). Nunca registra ni devuelve el texto
        /// de la contraseña, el hash ni el salt.
        /// </summary>
        public static Resultado Verificar(string contrasena, string claveAlmacenada)
        {
            if (string.IsNullOrEmpty(claveAlmacenada))
            {
                return Resultado.Incorrecto();
            }

            if (!EsHashPBKDF2(claveAlmacenada))
            {
                // Contraseña legacy (texto plano) pendiente de migración.
                bool coincide = CompararEnTiempoConstante(contrasena, claveAlmacenada);
                return new Resultado(coincide, true);
            }

            string[] partes = claveAlmacenada.Split('$');
            if (partes.Length != 4)
            {
                return Resultado.Incorrecto();
            }

            int iteraciones;
            if (!int.TryParse(partes[1], out iteraciones)
                || iteraciones <= 0
                || iteraciones > IteracionesMaximas)
            {
                return Resultado.Incorrecto();
            }

            try
            {
                byte[] salt = Convert.FromBase64String(partes[2]);
                byte[] hashEsperado = Convert.FromBase64String(partes[3]);

                // Formato estricto: salt de 16 bytes y hash derivado de 32 bytes.
                // Cualquier otra longitud (incluidos arreglos vacios) se rechaza
                // sin derivar ni comparar, evitando aceptar valores malformados.
                if (salt.Length != LongitudSalt || hashEsperado.Length != LongitudHash)
                {
                    return Resultado.Incorrecto();
                }

                using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(contrasena, salt, iteraciones))
                {
                    byte[] hashCalculado = pbkdf2.GetBytes(LongitudHash);
                    return new Resultado(CompararBytesEnTiempoConstante(hashCalculado, hashEsperado), false);
                }
            }
            catch (FormatException)
            {
                // Base64 invalido: se rechaza la credencial sin exponer el dato.
                return Resultado.Incorrecto();
            }
            catch (ArgumentException)
            {
                // Salt/iteraciones fuera del rango aceptado por PBKDF2: se rechaza.
                return Resultado.Incorrecto();
            }
        }

        /// <summary>
        /// Comparación de cadenas en tiempo constante (sin cortocircuito por contenido).
        /// </summary>
        private static bool CompararEnTiempoConstante(string a, string b)
        {
            return CompararBytesEnTiempoConstante(
                Encoding.UTF8.GetBytes(a ?? string.Empty),
                Encoding.UTF8.GetBytes(b ?? string.Empty));
        }

        /// <summary>
        /// Comparación de arreglos de bytes en tiempo constante. La verificación
        /// de longitud se hace primero (no revela contenido, solo estructura).
        /// </summary>
        private static bool CompararBytesEnTiempoConstante(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }

            int diferencia = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diferencia |= a[i] ^ b[i];
            }

            return diferencia == 0;
        }

        /// <summary>
        /// Resultado de una verificación de contraseña.
        /// EsLegacy = true indica que el valor almacenado era texto plano
        /// pendiente de migración a PBKDF2.
        /// </summary>
        public sealed class Resultado
        {
            public bool EsCorrecto { get; private set; }

            public bool EsLegacy { get; private set; }

            internal Resultado(bool esCorrecto, bool esLegacy)
            {
                EsCorrecto = esCorrecto;
                EsLegacy = esLegacy;
            }

            internal static Resultado Incorrecto()
            {
                return new Resultado(false, false);
            }
        }
    }
}