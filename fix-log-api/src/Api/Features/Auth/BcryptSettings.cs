namespace FixLog.Api.Features.Auth;

public class BcryptSettings
{
    public const string SectionName = "BcryptSettings";

    public int WorkFactor { get; set; } = 12;
}
