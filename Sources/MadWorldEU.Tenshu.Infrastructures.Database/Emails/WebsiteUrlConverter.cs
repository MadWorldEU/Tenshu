using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MadWorldEU.Tenshu.Emails;

public sealed class WebsiteUrlConverter() : ValueConverter<WebsiteUrl, string>(
    valueObject => valueObject.Value,
    value => WebsiteUrl.Create(value));
