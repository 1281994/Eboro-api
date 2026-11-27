using System.Security.Cryptography;
namespace Eboro_api.Shared.Utils
{
    public class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 20;
        private const int Iterations = 10000;

        /// <summary>
        /// Crea un hash de la contraseña usando un salt aleatorio.
        /// </summary>
        /// <param name="password">La contraseña a hashear.</param>
        /// <returns>Una tupla que contiene el hash de la contraseña y el salt.</returns>
        public static (byte[] hash, byte[] salt) HashPassword(string password)
        {
            // Generar un salt criptográficamente seguro usando RandomNumberGenerator
            byte[] salt = new byte[SaltSize];
            RandomNumberGenerator.Fill(salt);

            // Crear el hash de la contraseña usando PBKDF2
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(HashSize);

            return (hash, salt);
        }

        /// <summary>
        /// Verifica si una contraseña coincide con un hash y salt dados.
        /// </summary>
        /// <param name="password">La contraseña a verificar.</param>
        /// <param name="storedHash">El hash almacenado en la base de datos.</param>
        /// <param name="storedSalt">El salt almacenado en la base de datos.</param>
        /// <returns>Verdadero si la contraseña coincide, falso en caso contrario.</returns>
        public static bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt)
        {
            // Volver a hashear la contraseña proporcionada con el salt almacenado
            var pbkdf2 = new Rfc2898DeriveBytes(password, storedSalt, Iterations, HashAlgorithmName.SHA256);
            byte[] providedHash = pbkdf2.GetBytes(HashSize);

            // Comparación de bytes para evitar ataques de temporización
            return CryptographicOperations.FixedTimeEquals(providedHash, storedHash);
        }
    }
}
