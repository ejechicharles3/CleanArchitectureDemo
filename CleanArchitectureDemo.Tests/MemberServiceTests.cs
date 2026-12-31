using CleanArchitectureDemo.Application.DTOs;
using CleanArchitectureDemo.Application.Implementations.Services;
using CleanArchitectureDemo.Application.Interfaces;
using CleanArchitectureDemo.Application.Interfaces.Repositories;
using Moq;
using System.Timers;

namespace CleanArchitectureDemo.Tests;

public class MemberServiceTests
{
    private readonly Mock<IMemberRepository> _memberRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly MemberService _memberService;

    public MemberServiceTests()
    {
        _memberRepositoryMock = new Mock<IMemberRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _memberService = new MemberService(
            _memberRepositoryMock.Object,
            _unitOfWorkMock.Object
        );
    }

    [Fact]
    public async Task CreateMemberAsync_ShouldCreateMember_WhenValidDetailsAreProvided()
    {
        var memberDto = new CreateMemberDto
        {
            FirstName = "James",
            LastName = "Joe",
            Email = "my@example.com"
        };

        _memberRepositoryMock
            .Setup(x => x.GetByEmailAsync(memberDto.Email))
            .ReturnsAsync((Domain.Entities.Member?)null);

        var result = await _memberService.CreateMemberAsync(memberDto);

        Assert.NotNull(result);
        Assert.Equal(memberDto.FirstName, result.FirstName);
        Assert.Equal(memberDto.LastName, result.LastName);
        Assert.Equal(memberDto.Email, result.Email);

        _memberRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Domain.Entities.Member>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.CompleteAsync(),
            Times.Once);
    }
}