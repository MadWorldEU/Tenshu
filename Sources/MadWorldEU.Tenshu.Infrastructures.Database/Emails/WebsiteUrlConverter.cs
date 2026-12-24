using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Stores a <see cref="WebsiteUrl"/> as a single <c>varchar</c> column. Reading validates the value again with <see cref="WebsiteUrl.Create"/>.</summary>
public sealed class WebsiteUrlConverter() : ValueConverter<WebsiteUrl, string>(
    valueObject => valueObject.Value,
    value => WebsiteUrl.Create(value));
