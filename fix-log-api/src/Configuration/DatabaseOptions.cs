namespace FixLog.Api.Configuration;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public bool RunMigrations { get; set; }
}
