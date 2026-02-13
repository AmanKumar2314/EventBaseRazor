using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

public class ErrorModel : PageModel
{
    public int? ResponseStatusCode { get; set; }
    public string Message { get; set; } = "An error occurred.";

    public void OnGet(int? statusCode = null)
    {
        ResponseStatusCode = statusCode;
        if (statusCode == 404) Message = "Page not found.";
    }
}
