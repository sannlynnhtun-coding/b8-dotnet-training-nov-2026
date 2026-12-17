using Nov2026.ConsoleApp.Services;

AdoDotNetService adoDotNetService = new AdoDotNetService();
adoDotNetService.Read();

//DapperService dapperService = new DapperService();
////dapperService.Read();
////dapperService.Create();
//dapperService.Edit();

Console.Write("Press any key to continue...");
Console.ReadLine();