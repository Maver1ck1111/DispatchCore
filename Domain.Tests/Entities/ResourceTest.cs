using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

using FluentAssertions;

namespace Domain.Tests.Entities;

public class ResourceTest
{
    private static Resource CreateCorrectResourceWithNonWorkingDays()
    {
        var resource = Resource.Create("test", ResourceType.Human, Guid.NewGuid()).Value!;
        resource.AddNonWorkingDayTime(CreateCorrectNonWorkingDateTime(
            new DateTime(new DateOnly(2026, 12, 1), new TimeOnly(10, 30)),
            new DateTime(new DateOnly(2026, 12, 3), new TimeOnly(10, 30))));

        return resource;
    }

    private static NonWorkingDayTime CreateCorrectNonWorkingDateTime(DateTime start, DateTime end) => NonWorkingDayTime.Create(start, end).Value!;
    
    public static TheoryData<string, ResourceType, Guid> InvalidResorcesInputs => new()
    {
        { "test", ResourceType.Human, Guid.Empty },
        { string.Empty, ResourceType.Human, Guid.NewGuid() }
    };

    public static TheoryData<Resource, NonWorkingDayTime> InvalidNonWorkingDayTimesInputs => new()
    {
        {
            CreateCorrectResourceWithNonWorkingDays(),
            CreateCorrectNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 11, 30), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 2), new TimeOnly(10, 30))
            )
        }, // Non working day with left overlap
        {
            CreateCorrectResourceWithNonWorkingDays(),
            CreateCorrectNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 12, 2), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 4), new TimeOnly(10, 30))
            )
        }, // Non working day with right overlap
        {
            CreateCorrectResourceWithNonWorkingDays(),
            CreateCorrectNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 11, 30), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 4), new TimeOnly(10, 30))
            )
        }, // Non working day on top another record
        {
            CreateCorrectResourceWithNonWorkingDays(),
            CreateCorrectNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 12, 2), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 2), new TimeOnly(11, 30))
            )
        } // Non working day inside another one
    };

    // checking the touching date time
    public static TheoryData<Resource, NonWorkingDayTime> CorrectNonWorkingDayTimesInputs => new()
    {
        {
            CreateCorrectResourceWithNonWorkingDays(),
            CreateCorrectNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 11, 30), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 1), new TimeOnly(10, 30))
            )
        }, 
        {
            CreateCorrectResourceWithNonWorkingDays(),
            CreateCorrectNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 12, 3), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 5), new TimeOnly(10, 30))
            )
        },
        {
            CreateCorrectResourceWithNonWorkingDays(),
            CreateCorrectNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 11, 3), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 11, 5), new TimeOnly(10, 30))
            )
        }, // just correct value
    };

    public static TheoryData<Resource, DateTime, TimeSpan> InccorectValuesForCheckingIsAvailableInputs => new()
    {
        {
            CreateCorrectResourceWithNonWorkingDays(), 
             new DateTime(new DateOnly(2026,12,1), new TimeOnly(10, 0)),
             new TimeSpan(1, 0, 0)
        },
        {
            CreateCorrectResourceWithNonWorkingDays(),
            new DateTime(new DateOnly(2026,11,30), new TimeOnly(10, 0)),
            new TimeSpan(30, 1, 0, 0)
        },
        {
            CreateCorrectResourceWithNonWorkingDays(),
            new DateTime(new DateOnly(2026,12,3), new TimeOnly(10, 0)),
            new TimeSpan(1, 0, 0)
        },
        {
            CreateCorrectResourceWithNonWorkingDays(),
            new DateTime(new DateOnly(2026,12,2), new TimeOnly(10, 0)),
            new TimeSpan(1, 0, 0)
        },
    };

    public static TheoryData<Resource, DateTime, TimeSpan> CorrectValuesForCheckingIsAvailableInputs => new()
    {
        {
            CreateCorrectResourceWithNonWorkingDays(),
            new DateTime(new DateOnly(2026,12,5), new TimeOnly(10, 0)),
            new TimeSpan(1, 0, 0)
        },
        {
            CreateCorrectResourceWithNonWorkingDays(),
            new DateTime(new DateOnly(2026,12,4), new TimeOnly(10, 0)),
            new TimeSpan(1, 0, 0)
        }
    };
    
    [Theory]
    [MemberData(nameof(InvalidResorcesInputs))]
    public void CreateResourceWithSingleErrors(string name, ResourceType type, Guid branchId)
    {
        var result = Resource.Create(name, type, branchId);
        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateResourceWithEmptyValues_ShouldReturnValidationErrors()
    {
        var result = Resource.Create(string.Empty, ResourceType.Human, Guid.Empty);

        CommonTests.CheckMiltpleErrors(result, 2, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateResource_ShouldReturnSuccess()
    {
        var result = Resource.Create("test", ResourceType.Human, Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }
    
    [Theory]
    [MemberData(nameof(InvalidNonWorkingDayTimesInputs))]
    public void AddNonWorkingDaysWitnInccorrectInputs(Resource resource, NonWorkingDayTime nonWorkingDayTime)
    {
        var result = resource.AddNonWorkingDayTime(nonWorkingDayTime);
        CommonTests.CheckSingleError(result, ErrorType.Conflict);
    }
    
    [Theory]
    [MemberData(nameof(CorrectNonWorkingDayTimesInputs))]
    public void AddNonWorkingDaysWitnCorrectInputs(Resource resource, NonWorkingDayTime nonWorkingDayTime)
    {
        var result = resource.AddNonWorkingDayTime(nonWorkingDayTime);
        CommonTests.CheckSuccess(result);
    }

    [Theory]
    [MemberData(nameof(InccorectValuesForCheckingIsAvailableInputs))]
    public void CheckIsAvailableNethodWithIncorrectValues(Resource resource, DateTime start, TimeSpan forHowLong)
    {        
        var result = resource.IsAvailable(start, forHowLong);
        result.Should().Be(false);
    }
    
    [Theory]
    [MemberData(nameof(CorrectValuesForCheckingIsAvailableInputs))]
    public void CheckIsAvailableNethodWithCorrectValues(Resource resource, DateTime start, TimeSpan forHowLong)
    {        
        var result = resource.IsAvailable(start, forHowLong);
        result.Should().Be(true);
    }
}
