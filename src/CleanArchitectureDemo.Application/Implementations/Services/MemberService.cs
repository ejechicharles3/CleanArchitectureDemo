using CleanArchitectureDemo.Application.DTOs;
using CleanArchitectureDemo.Application.Interfaces;
using CleanArchitectureDemo.Application.Interfaces.Repositories;
using CleanArchitectureDemo.Application.Interfaces.Services;
using CleanArchitectureDemo.Domain.Entities;

namespace CleanArchitectureDemo.Application.Implementations.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MemberService(
        IMemberRepository memberRepository,
        IUnitOfWork unitOfWork)
    {
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<MemberDto> CreateMemberAsync(CreateMemberDto member)
    {
        var existingMember = await _memberRepository
            .GetByEmailAsync(member.Email);

        if (existingMember != null)
            throw new InvalidOperationException(
                "A member with this email already exists.");

        var newMember = new Member(
            member.FirstName,
            member.LastName,
            member.Email
        );

        await _memberRepository.AddAsync(newMember);
        await _unitOfWork.CompleteAsync();

        return new MemberDto
        {
            Id = newMember.Id,
            FirstName = newMember.FirstName,
            LastName = newMember.LastName,
            Email = newMember.Email,
            DateJoined = newMember.DateJoined
        };
    }

    public async Task<MemberDto?> GetMemberByIdAsync(int id)
    {
        var member = await _memberRepository.GetAsync(id);

        if (member == null)
            return null;

        return new MemberDto
        {
            Id = member.Id,
            FirstName = member.FirstName,
            LastName = member.LastName,
            Email = member.Email,
            DateJoined = member.DateJoined
        };
    }
}