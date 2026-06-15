namespace GestionEstudiantes1.Validators
{
    public static class RegexPatterns
    {
        public const string SoloLetras =
            @"^[A-Za-zÁÉÍÓÚáéíóúÑñ ]{2,50}$";

        public const string Email =
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        public const string Telefono =
            @"^\+?(569|591)\d{8}$";

        public const string Nit =
            @"^(\d{10}|\d{7}-\d{4})$";
    }
}