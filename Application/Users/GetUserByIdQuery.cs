using MediatR;
using HostelManagementSystem.Application.DTOs;


namespace HostelManagementSystem.Application.Users;


public record GetUserByIdQuery(int Id):IRequest<UserDto?>;