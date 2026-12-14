using System.Reflection;
using System.Xml.Linq;
using static NuanceLabs.Api.Test.Support.Offenders;

namespace NuanceLabs.Api.Test.Core;

/// <summary>Repository-wide rules: public members are documented, and prose carries no em dashes.</summary>
public class PublicSurfaceTests
{
	private static readonly Assembly Library = typeof(NuanceLabsClient).Assembly;

	private static HashSet<string> DocumentedMembers()
	{
		var path = Path.ChangeExtension(Library.Location, ".xml");
		File.Exists(path).Should().BeTrue("the library generates its XML documentation file, which the tests need beside the assembly");
		return [.. XDocument.Load(path).Descendants("member")
			.Where(m => m.Element("summary") is { } summary && summary.Value.Trim().Length > 0 || m.Element("inheritdoc") is not null)
			.Select(m => (string)m.Attribute("name")!)];
	}

	[Fact]
	public void EveryPublicTypeAndMember_HasXmlDocumentation()
	{
		var documented = DocumentedMembers();
		const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
		var missing = new List<string>();
		foreach (var type in Library.GetExportedTypes())
		{
			if (!documented.Contains($"T:{type.FullName}"))
			{
				missing.Add($"T:{type.FullName}");
			}

			missing.AddRange(type.GetProperties(flags).Select(p => $"P:{type.FullName}.{p.Name}").Where(id => !documented.Contains(id) && !documented.Any(d => d.StartsWith(id + "(", StringComparison.Ordinal))));
			missing.AddRange(type.GetFields(flags).Where(f => !f.IsSpecialName).Select(f => $"F:{type.FullName}.{f.Name}").Where(id => !documented.Contains(id)));
			missing.AddRange(type.GetMethods(flags).Where(m => !m.IsSpecialName).Select(m => $"M:{type.FullName}.{m.Name}").Where(id => !documented.Any(d => d.StartsWith(id, StringComparison.Ordinal))));
		}

		AssertNone(missing, "every public type and member needs an XML summary");
	}

	[Fact]
	public void SourceAndDocs_HaveNoEmDashes()
	{
		var root = FindRoot();
		var offending = Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
			.Where(f => (f.EndsWith(".cs", StringComparison.Ordinal) || f.EndsWith(".md", StringComparison.Ordinal))
				&& !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
				&& !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
				&& !f.Contains($"{Path.DirectorySeparatorChar}temp{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
			.Where(f => File.ReadAllText(f).Contains((char)0x2014))
			.Select(f => Path.GetRelativePath(root, f));

		AssertNone(offending, "prose, comments and docs use no em dashes");
	}

	private static string FindRoot()
	{
		var directory = new DirectoryInfo(AppContext.BaseDirectory);
		while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "NuanceLabs.Api.slnx")))
		{
			directory = directory.Parent;
		}

		return directory?.FullName ?? throw new InvalidOperationException("Could not find the repository root (NuanceLabs.Api.slnx).");
	}
}
