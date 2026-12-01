namespace BBAY;

public static class BBAYDbProperties
{
    public static string DbTablePrefix { get; set; } = "BBAY";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "BBAY";
}
