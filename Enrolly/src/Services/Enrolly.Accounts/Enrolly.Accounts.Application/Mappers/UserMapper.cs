using Enrolly.Accounts.Application.DTOs;
using Enrolly.Accounts.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace Enrolly.Accounts.Application.Mappers;

[Mapper(RequiredEnumMappingStrategy = RequiredMappingStrategy.None)]
public partial class UserMapper
{
    public partial UserViewDto ToView(User user);
}