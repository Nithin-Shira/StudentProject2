using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    private const string SessionKey = "IsAdmin";

    [HttpGet]
    public IActionResult Login(string returnUrl = "/")
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password, string returnUrl = "/")
    {
        if (username == "admin" && password == "Password123!")
        {
            HttpContext.Session.SetString(SessionKey, "true");
            return LocalRedirect(returnUrl);
        }

        ViewBag.Error = "Invalid username or password.";
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Remove(SessionKey);
        return RedirectToAction("Login");
    }

    public static bool IsAdmin(HttpContext ctx)
        => ctx.Session.GetString(SessionKey) == "true";
}
