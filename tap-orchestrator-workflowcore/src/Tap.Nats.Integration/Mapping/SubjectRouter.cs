namespace Tap.Nats.Integration.Mapping;

public sealed class SubjectRouter
{
    public string BuildOutbound(string machineId, string targetToken) => $"{machineId}.TAP.{targetToken}";

    public string GetMachineId(string subject)
    {
        var parts = subject.Split('.', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[0] : string.Empty;
    }
}
