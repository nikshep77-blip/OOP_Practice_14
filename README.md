# OOP Practice 13
C# / .NET 8.0. Каталог персонажів та текстові документи.

```powershell
dotnet build Lab2.CLI/Lab2.CLI.csproj
dotnet test Lab2.Tests/Lab2.Tests.csproj
dotnet run --project Lab2.CLI -- --chars
```
Команди: help, refresh, list, info amber, create, save, load, exit. Режим документів: --text. Без аргументів — меню. Див. [дизайн-документ](DESIGN.md). API потребує інтернету; URL графіки API веде до папки з ресурсами, доступність не перевірена.
