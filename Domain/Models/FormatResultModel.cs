namespace Domain.Models;

public static class FormatResultModel<T> {
    public static T Success(T Data) => Data;

    public static dynamic Failure(string errorMessage, T data) => new {
        error = new {
            message = errorMessage,
            data
        }
    };
}