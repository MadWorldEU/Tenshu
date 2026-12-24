using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MadWorldEU.Tenshu.Common;

public sealed class UserIdConverter() : ValueConverter<UserId, Guid>(
    valueObject => valueObject.Value,
    value => UserId.Create(value));
