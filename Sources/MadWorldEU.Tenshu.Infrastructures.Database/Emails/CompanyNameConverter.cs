using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MadWorldEU.Tenshu.Emails;

public sealed class CompanyNameConverter() : ValueConverter<CompanyName, string>(
    valueObject => valueObject.Value,
    value => CompanyName.Create(value));
