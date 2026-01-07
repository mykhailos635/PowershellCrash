# PowerShell Crash Reproduction

This repository demonstrates an unrecoverable crash with `ExecutionEngineException` when executing PowerShell commands using the `Microsoft.PowerShell.SDK` on .NET 10.

## Issue

The minimal reproduction code attempts to execute a `Show-Command` PowerShell script using `Microsoft.PowerShell.SDK`. 

**On .NET 10:** The application crashes
**On .NET 9:** The application executes successfully

## Running the Code

### On .NET 10 (crashes)
```bash
dotnet run
```

### On .NET 9 (works)
Update the `PowerhsellCrash.csproj` to target .NET 9:
```xml
<TargetFramework>net9.0</TargetFramework>
```

Then run:
```bash
dotnet run
```

## Environment

- **PowerShell SDK:** Microsoft.PowerShell.SDK 7.4.13
- **Target Framework:** net10.0 (crashes) or net9.0 (works)

## Code

The `Program.cs` contains the minimal reproduction that creates a PowerShell instance and executes `Show-Command`.

