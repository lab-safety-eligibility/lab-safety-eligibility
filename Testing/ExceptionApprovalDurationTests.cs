using Business.Services;
using Moq;
using Shared.Entities;
using Shared.Enums;
using Shared.Repositories;

namespace Testing;

public class ExceptionApprovalDurationTests
{
    private static AccessException BuildException(DateOnly startsOn, DateOnly endsOn)
        => new()
        {
            Id = Guid.NewGuid(),
            PersonId = Guid.NewGuid(),
            Status = ExceptionStatus.Requested,
            Reason = "Make-up lab",
            RequestedBy = "Student",
            StartsOn = startsOn,
            EndsOn = endsOn
        };

    [Fact]
    public async Task ApproveAsync_RejectsExceptionLongerThanMaximum()
    {
        var exception = BuildException(new DateOnly(2026, 12, 20), new DateOnly(2027, 1, 10));
        var exceptions = new Mock<IAccessExceptionRepository>();
        exceptions
            .Setup(x => x.GetByIdAsync(exception.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(exception);

        var service = new ExceptionApprovalService(exceptions.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ApproveAsync(exception.Id, PersonRole.Coordinator, Guid.NewGuid()));
    }

    [Fact]
    public async Task ApproveAsync_AllowsExceptionAtMaximumDuration()
    {
        var startsOn = new DateOnly(2026, 12, 20);
        var exception = BuildException(startsOn, startsOn.AddDays(14));
        var exceptions = new Mock<IAccessExceptionRepository>();
        exceptions
            .Setup(x => x.GetByIdAsync(exception.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(exception);

        var service = new ExceptionApprovalService(exceptions.Object);

        await service.ApproveAsync(exception.Id, PersonRole.Coordinator, Guid.NewGuid());

        Assert.Equal(ExceptionStatus.Approved, exception.Status);
    }
}
