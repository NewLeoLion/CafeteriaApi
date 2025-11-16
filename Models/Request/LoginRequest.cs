namespace CafeteriaApi.Models.Request;

public record LoginRequest(
    string Email,
    string Password
);
