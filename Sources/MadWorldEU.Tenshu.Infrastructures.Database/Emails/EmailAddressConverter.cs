using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MadWorldEU.Tenshu.Emails;

public sealed class EmailAddressConverter() : ValueConverter<EmailAddress, string>(
    valueObject => valueObject.Value,
    value => EmailAddress.Create(value));
