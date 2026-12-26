using System.Text.Json.Serialization;
using KoFi.Client.Models;

namespace KoFi.Client.Json;

/// <summary>
/// Provides source-generated JSON serialization metadata for Ko-fi payload models.
/// </summary>
/// <remarks>
/// This context enables trimming- and AOT-friendly JSON processing without relying on
/// runtime reflection-based serialization metadata generation.
/// </remarks>
// A repeated key fails: another reader of the same payload could take the other value.
[JsonSourceGenerationOptions(
    AllowDuplicateProperties = false,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    PropertyNamingPolicy = JsonKnownNamingPolicy.Unspecified,
    DefaultIgnoreCondition = JsonIgnoreCondition.Never,
    WriteIndented = false
)]
[JsonSerializable(typeof(KoFiPayload))]
[JsonSerializable(typeof(KoFiShopItem))]
[JsonSerializable(typeof(KoFiShipping))]
internal sealed partial class KoFiJsonSerializerContext : JsonSerializerContext;
