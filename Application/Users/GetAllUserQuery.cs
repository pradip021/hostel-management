using MediatR;
using HostelManagementSystem.Application.DTOs;
using System.Collections.Generic;


namespace HostelManagementSystem.Application.Users;

public record GetAllUserQuery():IRequest<List<UserDto>>;
