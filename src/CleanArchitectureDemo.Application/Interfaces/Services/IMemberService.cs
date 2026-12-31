using CleanArchitectureDemo.Application.DTOs;

namespace CleanArchitectureDemo.Application.Interfaces.Services;
public interface IMemberService
{
    Task<MemberDto?> GetMemberByIdAsync(int id);

    Task<MemberDto> CreateMemberAsync(CreateMemberDto member);
}