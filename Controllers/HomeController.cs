using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace GesDoc.Controllers;

public class HomeController : Controller
{

    public IActionResult TestLog(int id = 0)
    {

        if (User.Identity?.IsAuthenticated == true)
        {
            Log.Information("Usuario {Username} accedió al Test", User.Identity.Name);
        }

        try
        {
            if (id != 0) throw new Exception($"El {id} es distinto de 0");    
        }
        catch(Exception ex)
        {
            Log.Error(ex, "El usuario no acertó el número mágico {0} {1}", 0, id);
            Log.Warning(ex, "El usuario no acertó el número mágico {0} {1}", 0, id);
            Log.Information(ex, "El usuario no acertó el número mágico {0} {1}", 0, id);
            Log.Debug(ex, "El usuario no acertó el número mágico {0} {1}", 0, id);
        }

        return RedirectToAction("Index");


    }

    public IActionResult Index()
    {
        return View();
    }
}
