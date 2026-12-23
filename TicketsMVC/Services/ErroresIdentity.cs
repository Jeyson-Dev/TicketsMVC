using Microsoft.AspNetCore.Identity;

namespace TicketsMVC.Services
{
    // MENSAJES DE ERROR DE IDENTITY EN ESPAÑOL (APARECEN AL CREAR UNA CUENTA)
    // Se activa en Program.cs con .AddErrorDescriber<ErroresIdentity>()
    public class ErroresIdentity : IdentityErrorDescriber
    {
        // EL Code NO SE TRADUCE: ES EL IDENTIFICADOR INTERNO DEL ERROR
        private static IdentityError Error(string codigo, string mensaje) =>
            new() { Code = codigo, Description = mensaje };

        public override IdentityError DefaultError() =>
            Error(nameof(DefaultError), "Ocurrió un error. Inténtalo de nuevo.");

        public override IdentityError ConcurrencyFailure() =>
            Error(nameof(ConcurrencyFailure), "Los datos cambiaron mientras los editabas. Recarga la página e inténtalo de nuevo.");

        // EL CORREO SE USA TAMBIEN COMO NOMBRE DE USUARIO, POR ESO SE HABLA DE "CORREO"
        public override IdentityError DuplicateUserName(string userName) =>
            Error(nameof(DuplicateUserName), $"Ya existe una cuenta con el correo {userName}.");

        public override IdentityError DuplicateEmail(string email) =>
            Error(nameof(DuplicateEmail), $"Ya existe una cuenta con el correo {email}.");

        public override IdentityError InvalidUserName(string? userName) =>
            Error(nameof(InvalidUserName), $"El correo {userName} tiene caracteres no permitidos. Usa solo letras sin acentos, números y los símbolos - . _ @ +");

        public override IdentityError InvalidEmail(string? email) =>
            Error(nameof(InvalidEmail), $"El correo {email} no es válido.");

        // REGLAS DE CONTRASEÑA (SE CONFIGURAN EN Program.cs)
        public override IdentityError PasswordMismatch() =>
            Error(nameof(PasswordMismatch), "La contraseña es incorrecta.");

        public override IdentityError PasswordTooShort(int length) =>
            Error(nameof(PasswordTooShort), $"La contraseña debe tener al menos {length} caracteres.");

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            Error(nameof(PasswordRequiresUniqueChars), $"La contraseña debe tener al menos {uniqueChars} caracteres distintos.");

        public override IdentityError PasswordRequiresLower() =>
            Error(nameof(PasswordRequiresLower), "La contraseña debe tener al menos una letra minúscula (a-z).");

        public override IdentityError PasswordRequiresUpper() =>
            Error(nameof(PasswordRequiresUpper), "La contraseña debe tener al menos una letra mayúscula (A-Z).");

        public override IdentityError PasswordRequiresDigit() =>
            Error(nameof(PasswordRequiresDigit), "La contraseña debe tener al menos un número (0-9).");

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            Error(nameof(PasswordRequiresNonAlphanumeric), "La contraseña debe tener al menos un símbolo.");
    }
}
