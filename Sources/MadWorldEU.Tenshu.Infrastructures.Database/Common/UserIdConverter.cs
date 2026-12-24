using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MadWorldEU.Tenshu.Common;

/// <summary>Stores a <see cref="UserId"/> as a single <c>uuid</c> column. Reading validates the value again with <see cref="UserId.Create"/>.</summary>
public sealed class UserIdConverter() : ValueConverter<UserId, Guid>(
    valueObject => valueObject.Value,
    value => UserId.Create(value));
