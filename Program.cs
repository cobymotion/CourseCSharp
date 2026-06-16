// ================================================
// SISTEMA DE INVENTARIOS - CLASE 1.1 
// Estado: Mensaje de bienvenida 
// ================================================

var assaembly = System.Reflection.Assembly.GetExecutingAssembly();
var version = assaembly.GetName().Version;


Console.WriteLine(" Bienvenido al Sistema de Inventarios - Clase 1.1");
Console.WriteLine();
Console.WriteLine($"Version: {version}");
Console.WriteLine($"Plataforma: {Environment.OSVersion}");
Console.WriteLine($"Fecha y Hora: {DateTime.Now}");
Console.WriteLine($". NET Version: {Environment.Version}");
Console.WriteLine();
Console.WriteLine("Estado> Proyecto inicializado correctamente.");

