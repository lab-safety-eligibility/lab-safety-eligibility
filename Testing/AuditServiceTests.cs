using Business.Services;
using Moq;
using Shared.Entities;
using Shared.Repositories;

namespace Testing;

public class AuditServiceTests
{
    [Fact]
    public async Task RecordAsync_AddsAuditEntry()
    {
        var audit = new Mock<IAuditRepository>();
        var service = new AuditService(audit.Object);

        await service.RecordAsync(
            "Alihan",
            "Approve",
            "AccessException",
            "42",
            "Approved for 7 days");

        audit.Verify(x => x.AddAsync(
            It.Is<AuditEntry>(entry =>
                entry.Actor == "Alihan" &&
                entry.Action == "Approve" &&
                entry.EntityType == "AccessException" &&
                entry.EntityId == "42" &&
                entry.Details == "Approved for 7 days"),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
