using Shared;

namespace Modules.Payroll.Api.PayrollCostCenterMapping.Imports;

public class PayrollCostCenterMappingImportHandler : IImportHandler
{
    public string? UserScopes { get; set; }
    public string? DataAccessScopes { get; set; }
    public string? UserId { get; set; }
    public string? WorkspaceId { get; set; }
    public string? WorkspaceName { get; set; }
    public IImportLogStore? ImportLogStore { get; set; }
    public IFileStorage? FileStorage { get; set; }
    public string? ImportFileKey { get; set; }
    public string? ImportFileName { get; set; }
    public DateTime? ImportFileTimestamp { get; set; }
    public IImportProgressSink Progress { get; set; } = NullImportProgressSink.Instance;
    public string[] AllowedExtensions => [".csv"];

    public PayrollCostCenterMappingImportHandler(
        object db,
        object file,
        object user,
        object org,
        object scheme,
        object logger)
    {
    }

    public Task<BaseImportResult> ExecuteAsync(
        bool allowPartialImport = false,
        string? notes = null)
    {
        return Task.FromResult(new BaseImportResult());
    }
}
