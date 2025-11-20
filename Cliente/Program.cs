using System.Net.Http.Json;

// Configuración inicial del cliente HTTP
using var client = new HttpClient();
client.BaseAddress = new Uri("http://localhost:5000");

Console.Title = "CLIENTE RESTAURANTE";

while (true)
{
    Console.Clear();
    Console.WriteLine("=== GESTIÓN DE PERSONAL RESTAURANTE ===");
    Console.WriteLine("1. Listar Empleados con Turnos (Inciso C)");
    Console.WriteLine("2. Buscar Empleado y Mostrar Turnos (Inciso D)");
    Console.WriteLine("3. Asignar Turno (Inciso B)");
    Console.WriteLine("4. Salir");
    Console.Write("\nSeleccione una opción: ");

    var opcion = Console.ReadLine();
    Console.WriteLine();

    try
    {
        switch (opcion)
        {
            case "1": await ListarEmpleados(); break;
            case "2": await BuscarEmpleado(); break;
            case "3": await AsignarTurno(); break;
            case "4": return;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Error de conexión: {ex.Message}");
        Console.WriteLine("¿El servidor está encendido?");
        Console.ResetColor();
    }

    Console.WriteLine("\nPresione cualquier tecla para continuar...");
    Console.ReadKey();
}

// --- MÉTODOS DEL CLIENTE ---

async Task ListarEmpleados()
{
    var lista = await client.GetFromJsonAsync<List<EmpleadoDTO>>("/api/empleados");
    if (lista != null)
    {
        foreach (var item in lista)
        {
            ImprimirDetalle(item);
        }
    }
}

async Task BuscarEmpleado()
{
    Console.Write("Ingrese el ID del empleado: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        var response = await client.GetAsync($"/api/empleados/{id}");
        if (response.IsSuccessStatusCode)
        {
            var item = await response.Content.ReadFromJsonAsync<EmpleadoDTO>();
            ImprimirDetalle(item!);
        }
        else
        {
            Console.WriteLine("Empleado no encontrado.");
        }
    }
}

async Task AsignarTurno()
{
    Console.WriteLine("--- NUEVO TURNO ---");
    Console.Write("ID Empleado: ");
    if (!int.TryParse(Console.ReadLine(), out int idEmp)) return;

    Console.Write("Fecha Inicio (yyyy-MM-dd HH:mm): ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime inicio)) inicio = DateTime.Now;

    Console.Write("Fecha Fin (yyyy-MM-dd HH:mm): ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime fin)) fin = DateTime.Now.AddHours(8);

    var turno = new Turno(0, idEmp, inicio, fin);

    var response = await client.PostAsJsonAsync("/api/turnos", turno);

    if (response.IsSuccessStatusCode)
        Console.WriteLine("¡Turno asignado con éxito!");
    else
        Console.WriteLine($"Error: {await response.Content.ReadAsStringAsync()}");
}

void ImprimirDetalle(EmpleadoDTO item)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"ID: {item.Datos.Id} | {item.Datos.Nombre} - {item.Datos.Cargo}");
    Console.ResetColor();

    if (item.Turnos.Any())
    {
        foreach (var t in item.Turnos)
            Console.WriteLine($"   -> Turno: {t.FechaInicio:g} hasta {t.FechaFin:g}");
    }
    else
    {
        Console.WriteLine("   -> Sin turnos asignados.");
    }
    Console.WriteLine(new string('-', 40));
}

// --- MODELOS LOCALES (Espejo del servidor) ---
record Empleado(int Id, string Nombre, string Cargo);
record Turno(int Id, int IdEmpleado, DateTime FechaInicio, DateTime FechaFin);
record EmpleadoDTO(Empleado Datos, List<Turno> Turnos);