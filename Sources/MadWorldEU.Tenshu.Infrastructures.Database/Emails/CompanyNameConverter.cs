using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Stores a <see cref="CompanyName"/> as a single <c>varchar</c> column. Reading validates the value again with <see cref="CompanyName.Create"/>.</summary>
public sealed class CompanyNameConverter() : ValueConverter<CompanyName, string>(
    valueObject => valueObject.Value,
    value => CompanyName.Create(value));
