using System.Diagnostics;

// Close any other running copies of this app
var me = Process.GetCurrentProcess();
foreach (var other in Process.GetProcessesByName(me.ProcessName))
{
    if (other.Id == me.Id) continue;
    try
    {
        other.Kill();
        other.WaitForExit(3000);
    }
    catch {  }
}


var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();



app.UseDefaultFiles();  
app.UseStaticFiles();



app.Run();