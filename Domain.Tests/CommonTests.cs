using Domain.Enums;

using FluentAssertions;

namespace Domain.Tests;

public static class CommonTests
{
    public static void CheckSingleValidationError(Result result)
    {
        result.IsFailure.Should().Be(true);
        result.Errors.Count.Should().Be(1);
        result.Errors[0].Type.Should().Be(ErrorType.Validation);
    }

    public static void CheckMiltpleValidationErrors(Result result, int errorCount)
    {
        result.IsFailure.Should().Be(true);
        result.Errors.Count.Should().Be(errorCount);
        
        foreach (var error in result.Errors)
        {
            error.Type.Should().Be(ErrorType.Validation);
        }
    }
    
    public static void CheckSuccess<T>(Result<T> result)
    {
        result.IsSuccess.Should().Be(true);
        result.Value.Should().NotBeNull();
    }
}
