using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests;

public static class CommonFactory
{
    public static Branch CreateBranch(string? name = null, string? slug = null, Status? status = null, Guid? organisationId = null)
        => Branch.Create(name ?? "test", slug ?? "test", status ?? Status.Active, organisationId ?? Guid.NewGuid()).Value!;

    public static WorkingSchedule CreateWorkingHours(DayOfWeek? dayOfWeek = null, TimeOnly? startTime = null, TimeOnly? endTime = null)
        => WorkingSchedule.Create(dayOfWeek ?? DayOfWeek.Monday, startTime ?? new TimeOnly(10, 30), endTime ?? new TimeOnly(13, 30)).Value!;

    public static NonWorkingDayTime CreateNonWorkingDateTime(DateTime? start = null, DateTime? end = null)
        => NonWorkingDayTime.Create(
            start ?? new DateTime(new DateOnly(2026, 12, 1), new TimeOnly(10, 30)),
            end ?? new DateTime(new DateOnly(2026, 12, 3), new TimeOnly(10, 30))).Value!;

    public static Resource CreateResource(string? name = null, ResourceType? type = null, Guid? branchId = null)
        => Resource.Create(name ?? "test", type ?? ResourceType.Human, branchId ?? Guid.NewGuid()).Value!;

    public static Resource CreateResourceWithNonWorkingDays(NonWorkingDayTime? nonWorkingDayTime = null, Guid? branchId = null)
    {
        var resource = CreateResource(branchId: branchId);
        resource.AddNonWorkingDayTime(nonWorkingDayTime ?? CreateNonWorkingDateTime());

        return resource;
    }

    public static Service CreateService(
        string? name = null,
        Money? money = null,
        TimeSpan? duration = null,
        Guid? branchId = null,
        DispatchPolicy? dispatchPolicy = null,
        bool? allowMultiDay = null,
        BookingWindow? bookingWindow = null) =>

        Service.Create(
            name ?? "test",
            money ?? Money.Create(10, Currency.UAH).Value!,
            duration ?? new TimeSpan(1, 0, 0),
            branchId ?? Guid.NewGuid(),
            dispatchPolicy ?? DispatchPolicy.Manual(),
            allowMultiDay ?? false,
            bookingWindow ?? CreateBookingWindow()).Value!;

    public static Branch CreateBranchWithSchedule(WorkingSchedule? workingSchedule = null)
    {
        var branch = CreateBranch();
        branch.AddWorkingHours(workingSchedule ?? CreateWorkingHours());

        return branch;
    }

    public static Booking CreateBooking(Guid? branchId = null, Guid? serviceId = null, DateTime? dateTime = null, TimeSpan? duration = null, Guid? resourceId = null)
        => Booking.Create(
            branchId ?? Guid.NewGuid(),
            serviceId ?? Guid.NewGuid(),
            dateTime ?? new DateTime(new DateOnly(2039, 12, 1), new TimeOnly(10, 30)),
            duration ?? new TimeSpan(10, 30, 0),
            resourceId
            ).Value!;

    public static BookingWindow CreateBookingWindow(TimeSpan? minAdvancedTime = null, TimeSpan? maxAdvancedTime = null)
        => BookingWindow.Create(minAdvancedTime ?? new TimeSpan(2, 0, 0),
        maxAdvancedTime ?? new TimeSpan(30, 0, 0, 0)).Value!;

    public static Organisation CreateOrganisation(string? name = null, string? slug = null, Status? status = null)
        => Organisation.Create(name ?? "test", slug ?? "test", status ?? Status.Active).Value!;
}
