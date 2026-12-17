using Business.Services;
using Moq;
using Shared.Entities;
using Shared.Enums;
using Shared.Repositories;

namespace Testing;

public class ExceptionApprovalServiceTests
{
    [Fact]
    public async Task ApproveAsync_RejectsStudentApprover()
    {
        var exceptionId = Guid.NewGuid();
        var studentId = Guid.NewGuid();
        var exception = new AccessException
        {
            Id = exceptionId,
            PersonId = studentId,
            Status = ExceptionStatus.Requested,
            Reason = "Make-up lab",
            RequestedBy = "Student",
            StartsOn = new DateOnly(2026, 12, 18),
            EndsOn = new DateOnly(2026, 12, 25)
        };

        var exceptions = new Mock<IAccessExceptionRepository>();
        exceptions
            .Setup(x => x.GetByIdAsync(exceptionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(exception);

        var service = new ExceptionApprovalService(exceptions.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ApproveAsync(exceptionId, PersonRole.Student, studentId));
    }
}
