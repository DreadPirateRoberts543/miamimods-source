using System;
using System.Threading;
using System.Threading.Tasks;

namespace MiamiGraphics.Core.Services.CoreRedux;

public sealed class ReduxCleanSetIo
{
	public Func<Task<string?>> Rules { get; set; }

	public Func<string, string, CancellationToken, Task> FetchSmall { get; set; }

	public Func<string, string, CancellationToken, Task> FetchPatch { get; set; }

	public Func<CancellationToken, Task<string>> SourceManifest { get; set; }

	public Func<string, string, string, Task<ReduxCleanVerify>> Verify { get; set; }

	public Action<string>? Stage { get; set; }

	public Action<string>? Sub { get; set; }

	public Action? OnCacheHit { get; set; }

	public Action<string>? Log { get; set; }
}
