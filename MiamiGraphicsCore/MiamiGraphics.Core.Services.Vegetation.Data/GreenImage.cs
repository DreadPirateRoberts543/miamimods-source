using System;

namespace MiamiGraphics.Core.Services.Vegetation.Data;

public sealed class GreenImage
{
	public int Index { get; set; }

	public string Format { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }

	public int Levels { get; set; }

	public bool Green { get; set; }

	public string Sha256 { get; set; }

	public byte[] Payload { get; set; }

	public int LevelOffset(int level)
	{
		int num = 0;
		for (int i = 0; i < level; i++)
		{
			num += LevelBytes(i);
		}
		return num;
	}

	public int LevelBytes(int level)
	{
		return GreenPack.BlockBytes(Format, Math.Max(1, Width >> level), Math.Max(1, Height >> level));
	}

	public byte[] Level(int level)
	{
		return Payload.AsSpan(LevelOffset(level), LevelBytes(level)).ToArray();
	}
}
