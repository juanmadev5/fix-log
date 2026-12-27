using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Features.Customers.Services;
using FixLog.Api.Features.Reports.Domain;
using FixLog.Api.Features.Reports.Dtos;
using FixLog.Api.Features.Reports.Repositories;
using FixLog.Api.Features.Reports.Services;
using Moq;

namespace Api.UnitTests.Features.Reports;

public sealed class ReportServiceTests
{
    private const int UserId = 1;
    private const int CustomerId = 7;

    private readonly Mock<IReportRepository> _reportRepository = new();
    private readonly Mock<ICustomerService> _customerService = new();
    private readonly ReportService _service;

    public ReportServiceTests()
    {
        _service = new ReportService(_reportRepository.Object, _customerService.Object);
    }

    [Fact]
    public async Task Given_ForeignCustomer_When_CreatingReport_Then_SavesNothing()
    {
        // Given
        _customerService
            .Setup(service => service.GetAsync(CustomerId, UserId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new CustomerNotFoundException(CustomerId));

        // When
        var act = () => _service.CreateAsync(RequestDated(DateTime.UtcNow), UserId, TestContext.Current.CancellationToken);

        // Then
        await Assert.ThrowsAsync<CustomerNotFoundException>(act);
        _reportRepository.Verify(
            repository => repository.AddAsync(It.IsAny<Report>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Given_DateWithoutOffset_When_CreatingReport_Then_KeepsItAsUtc()
    {
        // Given
        var date = new DateTime(2026, 12, 11, 3, 0, 0, DateTimeKind.Unspecified);

        // When
        var report = await _service.CreateAsync(RequestDated(date), UserId, TestContext.Current.CancellationToken);

        // Then
        Assert.Equal(DateTime.SpecifyKind(date, DateTimeKind.Utc), report.Date);
        Assert.Equal(DateTimeKind.Utc, report.Date.Kind);
    }

    [Fact]
    public async Task Given_DateWithLocalOffset_When_CreatingReport_Then_ConvertsItToUtc()
    {
        // Given
        var instant = new DateTime(2026, 12, 11, 3, 0, 0, DateTimeKind.Utc);

        // When
        var report = await _service.CreateAsync(
            RequestDated(instant.ToLocalTime()), UserId, TestContext.Current.CancellationToken);

        // Then
        Assert.Equal(instant, report.Date);
        Assert.Equal(DateTimeKind.Utc, report.Date.Kind);
    }

    private static CreateReportRequest RequestDated(DateTime date) =>
        new(CustomerId, date, "Repair", IsCompleted: false, IsPaid: false, Cost: 10);
}
