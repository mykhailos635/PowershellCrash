using System.Management.Automation;

var ps = PowerShell.Create();
ps.AddScript("Show-Command");

try
{
    var results = ps.Invoke();
    Console.WriteLine($"Executed successfully. Output count: {results.Count}");
}
catch (Exception ex)
{
    Console.WriteLine($"Exception: {ex.GetType().Name}");
    Console.WriteLine($"Message: {ex.Message}");
    Console.WriteLine($"Stack: {ex.StackTrace}");
}
finally
{
    ps.Dispose();
}
