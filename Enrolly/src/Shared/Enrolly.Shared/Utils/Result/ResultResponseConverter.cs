using Microsoft.AspNetCore.Http;

namespace Enrolly.Shared.Logging.Utils.Result;

public static class ResultResponseConverter
{
    private static readonly (string Prefix, Func<string, IResult> Factory)[] ResponseFactory =
    {
        (ResultResponse.Conflict(),  static e => Results.Conflict(e)),
        (ResultResponse.NotFound(),  static e => Results.NotFound(e)),
        (ResultResponse.Forbidden(), static _ => Results.Forbid()),
        (ResultResponse.Internal(),  static e => Results.Problem(
            detail: e, statusCode: StatusCodes.Status500InternalServerError)),
    };

    public static IResult ToActionResult(this CSharpFunctionalExtensions.Result result)
        => IsSuccessOrOk(result.IsSuccess, result.Error)
            ? Results.NoContent()
            : MapFailure(result.Error);

    public static IResult ToActionResult<T>(this CSharpFunctionalExtensions.Result<T> result)
        => IsSuccessOrOk(result.IsSuccess, result.Error)
            ? Results.Ok(result.Value)
            : MapFailure(result.Error);

    private static bool IsSuccessOrOk(bool isSuccess, string error)
        => isSuccess || error.StartsWith(ResultResponse.Ok(), StringComparison.Ordinal);

    private static IResult MapFailure(string error)
    {
        foreach (var (prefix, response) in ResponseFactory)
            if (error.StartsWith(prefix, StringComparison.Ordinal))
                return response(error);

        return Results.BadRequest(error);
    }
}