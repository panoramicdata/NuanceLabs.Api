using System.Text.Json.Serialization;
using NuanceLabs.Api.Models;

namespace NuanceLabs.Api.Realtime;

/// <summary>A request the persona took on, the <c>delegation</c> field of <see cref="DelegationCreatedEvent"/>.</summary>
public sealed class DelegationInfo : NuanceLabsObject
{
	/// <summary>The request's id, such as <c>del_1</c> (<c>id</c>); use it as the <c>delegation_id</c> of an append that reports on it.</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The kind of object, <c>delegation</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>Who handles it: <c>responses</c> (your tools, run by Nuance) or <c>client</c> (your page) (<c>target</c>).</summary>
	[JsonPropertyName("target")]
	public string? Target { get; init; }
}
