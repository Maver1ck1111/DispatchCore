using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

using FluentAssertions;

namespace Domain.Tests.Entities;

public class ResourceTest
{

    public static TheoryData<string, ResourceType, Guid> InvalidResorcesInputs => new()
    {
        { "test", ResourceType.Human, Guid.Empty },
        { string.Empty, ResourceType.Human, Guid.NewGuid() }
    };

    public static TheoryData<Resource, NonWorkingDayTime> InvalidNonWorkingDayTimesInputs => new()
    {
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            CommonFactory.CreateNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 11, 30), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 2), new TimeOnly(10, 30))
            )
        }, // Non working day with left overlap
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            CommonFactory.CreateNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 12, 2), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 4), new TimeOnly(10, 30))
            )
        }, // Non working day with right overlap
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            CommonFactory.CreateNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 11, 30), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 4), new TimeOnly(10, 30))
            )
        }, // Non working day on top another record
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            CommonFactory.CreateNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 12, 2), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 2), new TimeOnly(11, 30))
            )
        } // Non working day inside another one
    };

    // checking the touching date time
    public static TheoryData<Resource, NonWorkingDayTime> CorrectNonWorkingDayTimesInputs => new()
    {
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            CommonFactory.CreateNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 11, 30), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 1), new TimeOnly(10, 30))
            )
        },
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            CommonFactory.CreateNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 12, 3), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 12, 5), new TimeOnly(10, 30))
            )
        },
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            CommonFactory.CreateNonWorkingDateTime(
                    new DateTime(new DateOnly(2026, 11, 3), new TimeOnly(10, 30)),
                    new DateTime(new DateOnly(2026, 11, 5), new TimeOnly(10, 30))
            )
        }, // just correct value
    };

    public static TheoryData<Resource, DateTime, TimeSpan> InccorectValuesForCheckingIsAvailableInputs => new()
    {
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
             new DateTime(new DateOnly(2026,12,1), new TimeOnly(10, 0)),
             new TimeSpan(1, 0, 0)
        },
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            new DateTime(new DateOnly(2026,11,30), new TimeOnly(10, 0)),
            new TimeSpan(30, 1, 0, 0)
        },
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            new DateTime(new DateOnly(2026,12,3), new TimeOnly(10, 0)),
            new TimeSpan(1, 0, 0)
        },
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            new DateTime(new DateOnly(2026,12,2), new TimeOnly(10, 0)),
            new TimeSpan(1, 0, 0)
        },
    };

    public static TheoryData<Resource, DateTime, TimeSpan> CorrectValuesForCheckingIsAvailableInputs => new()
    {
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
            new DateTime(new DateOnly(2026,12,5), new TimeOnly(10, 0)),
            new TimeSpan(1, 0, 0)
        },
        {
            CommonFactory.CreateResourceWithNonWorkingDays(),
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
        var result = resource.IsNotOnTimeOff(start, forHowLong);
        result.Should().Be(false);
    }

    [Theory]
    [MemberData(nameof(CorrectValuesForCheckingIsAvailableInputs))]
    public void CheckIsAvailableNethodWithCorrectValues(Resource resource, DateTime start, TimeSpan forHowLong)
    {
        var result = resource.IsNotOnTimeOff(start, forHowLong);
        result.Should().Be(true);
    }

    //Get free slots
    public static TheoryData<DateTime, DateTime, IEnumerable<(DateTime, DateTime)>, IEnumerable<(DateTime, DateTime)>> GetFreeSlots => new()
    {
        {
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0)),
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(11, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(12, 0)))
            },
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(11, 0))),
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(12, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0)))
            }
        }, // time off in the middle of working shift
        {
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0)),
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(9, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(12, 0)))
            },
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(12, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0))),
            }
        }, // time off with left overlap
        {
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0)),
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(15, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(19, 0)))
            },
            new List<(DateTime, DateTime)>()
            {
                 (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
                 new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(15, 0))),
            }
        }, // time off with right overlap
        {
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0)),
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(9, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(19, 0)))
            },
            new List<(DateTime, DateTime)>()
            {
            }
        }, // time off
        {
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0)),
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(11, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(12, 0))),
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(13, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(14, 0)))
            },
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(11, 0))),
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(12, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(13, 0))),
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(14, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0)))
            }
        }, // two time offs
        {
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0)),
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(15, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0))),
                (new DateTime(new DateOnly(2026, 12, 13), new TimeOnly(15, 0)),
                new DateTime(new DateOnly(2026, 12, 13), new TimeOnly(17, 0)))
            },
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(15, 0)))
            }
        }, // time off in next day, should inore it
        {
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0)),
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(15, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(17, 0))),
                (new DateTime(new DateOnly(2026, 12, 11), new TimeOnly(15, 0)),
                new DateTime(new DateOnly(2026, 12, 11), new TimeOnly(17, 0)))
            },
            new List<(DateTime, DateTime)>()
            {
                (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
                new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(15, 0)))
            }
        }, // time off in previous day, should inore it
    };

    [Theory]
    [MemberData(nameof(GetFreeSlots))]
    public void CheckGetFreeSlots(
        DateTime shiftStart,
        DateTime shiftEnd,
        IEnumerable<(DateTime, DateTime)> blocking,
        IEnumerable<(DateTime, DateTime)> result)
    {
        var resource = CommonFactory.CreateResource();
        var freeSlots = resource.GetFreeSlots(shiftStart, shiftEnd, blocking);

        freeSlots.Should().BeEquivalentTo(result);
    }

    [Fact]
    public void CheckGetFreeSlotsWithNonWorkingDayTime()
    {
        var resource = CommonFactory.CreateResource();
        resource.AddNonWorkingDayTime(NonWorkingDayTime.Create(
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(13, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(14, 0))
        ).Value!);

        var result = resource.GetFreeSlots(
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(18, 0)),
            null
        );

        var expectedResult = new List<(DateTime, DateTime)>()
        {
            (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(10, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(13, 0))),
            (new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(14, 0)),
            new DateTime(new DateOnly(2026, 12, 12), new TimeOnly(18, 0)))
        };

        result.Should().BeEquivalentTo(expectedResult);
    }
}
