namespace online_store_backend.Models;

public static class ReglasEnvio
{
    public static decimal Calcular(decimal subtotal) =>
        subtotal <= 0m || subtotal >= 999m ? 0m : 99m;
}
