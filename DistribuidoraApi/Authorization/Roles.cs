namespace DistribuidoraApi.Authorization
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Comercial = "Comercial";
        public const string Almacen = "Almacen";
        public const string Lector = "Lector";

        // Combinaciones (los atributos admiten varios roles separados por comas)
        public const string AdminComercial = Admin + "," + Comercial;
        public const string AdminAlmacen = Admin + "," + Almacen;
        public const string AdminComercialAlmacen = Admin + "," + Comercial + "," + Almacen;
    }
}