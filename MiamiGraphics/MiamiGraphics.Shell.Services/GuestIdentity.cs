using System;
using System.IO;
using System.Text.Json;

namespace MiamiGraphics.Shell.Services;

internal static class GuestIdentity
{
	private sealed class State
	{
		public string Uid { get; set; } = "guest";

		public string Username { get; set; } = "Guest";
	}

	private static readonly object Gate = new object();

	private static string PathFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MiamiGraphics", "config", "guest.json");

	public static (string Uid, string Username) Load()
	{
		lock (Gate)
		{
			try
			{
				if (File.Exists(PathFile))
				{
					State state = JsonSerializer.Deserialize<State>(File.ReadAllText(PathFile));
					if (state != null && !string.IsNullOrWhiteSpace(state.Uid))
					{
						return (state.Uid.Trim(), string.IsNullOrWhiteSpace(state.Username) ? "Guest" : state.Username.Trim());
					}
				}
			}
			catch
			{
			}
			return ("guest", "Guest");
		}
	}

	public static (string Uid, string Username) Save(string uid, string username)
	{
		string u = (string.IsNullOrWhiteSpace(uid) ? "guest" : uid.Trim());
		string n = (string.IsNullOrWhiteSpace(username) ? "Guest" : username.Trim());
		lock (Gate)
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(PathFile));
				File.WriteAllText(PathFile, JsonSerializer.Serialize(new State
				{
					Uid = u,
					Username = n
				}));
			}
			catch
			{
			}
		}
		return (u, n);
	}
}
