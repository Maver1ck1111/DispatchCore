using Domain.Enums;

using FluentAssertions;

namespace Domain.Tests;

public static class CommonTests
{
    public static void CheckSingleError(Result result, ErrorType errorType, string? errorMessage = null)
    {
        result.IsFailure.Should().Be(true);
        result.Errors.Count.Should().Be(1);
        result.Errors[0].Type.Should().Be(errorType);

        if (errorMessage is not null)
        {
            result.Errors[0].Description.Should().Be(errorMessage);
        }
    }

    public static void CheckMiltpleErrors(Result result, int errorCount, ErrorType errorTypes)
    {
        result.IsFailure.Should().Be(true);
        result.Errors.Count.Should().Be(errorCount);
        
        foreach (var error in result.Errors)
        {
            error.Type.Should().Be(errorTypes);
        }
    }
    
    public static void CheckSuccess<T>(Result<T> result)
    {
        result.IsSuccess.Should().Be(true);
        result.Value.Should().NotBeNull();
    }
    
    public static void CheckSuccess(Result result)
    {
        result.IsSuccess.Should().Be(true);
    }
}
