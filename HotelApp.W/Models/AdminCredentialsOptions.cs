namespace HotelApp.W.Models
{
    /// <summary>
    /// Credenciales del usuario demo de la Web. Antes estaban escritas directamente en
    /// AccountController; ahora se leen de configuración, manteniendo los mismos valores
    /// por defecto para no alterar el login existente.
    /// </summary>
    public sealed class AdminCredentialsOptions
    {
        public const string SectionName = "AdminCredentials";

        public string NombreUsuario { get; set; } = "admin";
        public string Clave { get; set; } = "123456";
    }
}
