namespace FixLog.Api.Configuration;

public sealed class BcryptOptions
{
    public const string SectionName = "BcryptSettings";

    public int WorkFactor { get; set; } = 12;
}
