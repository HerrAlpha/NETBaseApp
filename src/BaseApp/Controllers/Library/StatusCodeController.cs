namespace mindra.Controllers.Library;

using Microsoft.AspNetCore.Mvc;

public class StatusCodeController : ControllerBase
{
    public IActionResult SuccessResponse(string message, object? data = null, string statusCode = "200")
    {
        return StatusCode(int.Parse(statusCode), new
        {
            status = "success",
            message = message,
            data = data,
            status_code = statusCode
        });
    }

    public IActionResult ErrorResponse(string message, string statusCode = "400", object? details = null)
    {
        return StatusCode(int.Parse(statusCode), new
        {
            status = "error",
            message = message,
            details = details,
            status_code = statusCode
        });
    }

    public IActionResult Get200(object? data = null) => SuccessResponse("Data is retrieved successfully!", data);
    public IActionResult Delete200() => SuccessResponse("Data is deleted successfully!");
    public IActionResult Post201(object? data = null) => SuccessResponse("Data is created successfully!", data, "201");
    public IActionResult Put201(object? data = null) => SuccessResponse("Data is updated successfully!", data, "201");
    public IActionResult Get400() => ErrorResponse("Bad Request!", "400");
    public IActionResult GetUser400() => ErrorResponse("User already existed!", "400");
    public IActionResult GetTenant400() => ErrorResponse("Tenant already existed!", "400");
    public IActionResult GetDepartment400() => ErrorResponse("Department with this name / domain already existed!", "400");
    public IActionResult Get401(string? message = null) => ErrorResponse(message ?? "Unauthorized!", "401");
    public IActionResult Get403() => ErrorResponse("Forbidden!", "403");
    public IActionResult GetMessage403(string? message = null) => ErrorResponse(message ?? "Forbidden!", "403");
    public IActionResult Get404(string things) => ErrorResponse($"{things} Not Found!", "404");
    public IActionResult GetList404(string things, object data) => ErrorResponse($"{things} Not Found!", "404", data);
    public IActionResult Get405(string data) => ErrorResponse(data, "405");
    public IActionResult Get409(string data) => ErrorResponse(data, "409");
    public IActionResult Get422(object? details = null) => ErrorResponse("Unprocessable Entity!", "422", details);
    public IActionResult Get500() => ErrorResponse("Internal Server Error!", "500");
    public IActionResult Get503() => ErrorResponse("Service Unavailable!", "503");
    public IActionResult Get504() => ErrorResponse("Gateway Timeout!", "504");
    public IActionResult Get505() => ErrorResponse("HTTP Version Not Supported!", "505");
    public IActionResult Get507() => ErrorResponse("Insufficient Storage!", "507");
    public IActionResult Get511() => ErrorResponse("Network Authentication Required!", "511");
    public IActionResult Get520() => ErrorResponse("Unknown Error!", "520");
}
