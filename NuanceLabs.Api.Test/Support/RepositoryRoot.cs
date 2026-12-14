namespace NuanceLabs.Api.Test.Support;

/// <summary>Finds the repository root, the folder holding <c>NuanceLabs.Api.slnx</c>, above the test binaries.</summary>
internal static class RepositoryRoot
{
	/// <summary>The repository root.</summary>
	internal static string Path { get; } = Find();

	private static string Find()
	{
		var directory = new DirectoryInfo(AppContext.BaseDirectory);
		while (directory is not null && !File.Exists(System.IO.Path.Combine(directory.FullName, "NuanceLabs.Api.slnx")))
		{
			directory = directory.Parent;
		}

		return directory?.FullName ?? throw new InvalidOperationException("Could not find the repository root (NuanceLabs.Api.slnx).");
	}
}
