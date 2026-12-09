namespace MiamiGraphics.Shell.Services;

public sealed class DeltaUpdateResult
{
	public bool Applying { get; set; }

	public bool NoOp { get; set; }

	public string? Error { get; set; }

	public long DownloadedBytes { get; set; }

	public int FilesChanged { get; set; }

	public static DeltaUpdateResult Fail(string error)
	{
		return new DeltaUpdateResult
		{
			Error = error
		};
	}
}
