using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Stores a <see cref="EmailAddress"/> as a single <c>varchar</c> column. Reading validates the value again with <see cref="EmailAddress.Create"/>.</summary>
public sealed class EmailAddressConverter() : ValueConverter<EmailAddress, string>(
    valueObject => valueObject.Value,
    value => EmailAddress.Create(value));
