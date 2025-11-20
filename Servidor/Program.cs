using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// --- BASE DE DATOS EN MEMORIA ---
var empleados = new List<Empleado>
{
    new Empleado(1, "Juan Perez", "Chef"),
    new Empleado(2, "Ana Garcia", "Mesera"),
    new Empleado(3, "Luis Torres", "Cajero")
};

var turnos = new List<Turno>();

// --- ENDPOINTS ---

// INCISO C: LISTAR EMPLEADOS CON TURNOS
app.MapGet("/api/empleados", () =>
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Listando empleados con turnos...");

    var lista = empleados.Select(e => new EmpleadoDTO(
        e,
        turnos.Where(t => t.IdEmpleado == e.Id).ToList()
    ));

    return Results.Ok(lista);
});

// INCISO D: BUSCAR UN EMPLEADO Y MOSTRAR TURNO
app.MapGet("/api/empleados/{id}", (int id) =>
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Buscando empleado ID {id}...");

    var emp = empleados.FirstOrDefault(e => e.Id == id);

    if (emp == null) return Results.NotFound("Empleado no encontrado.");

    var susTurnos = turnos.Where(t => t.IdEmpleado == id).ToList();
    return Results.Ok(new EmpleadoDTO(emp, susTurnos));
});

// INCISO B: CREAR ASIGNAR TURNO
app.MapPost("/api/turnos", (Turno nuevoTurno) =>
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Asignando turno a empleado {nuevoTurno.IdEmpleado}...");

    if (!empleados.Any(e => e.Id == nuevoTurno.IdEmpleado))
        return Results.BadRequest("El ID de empleado no existe.");

    // Generar ID autoincremental
    var idTurno = turnos.Count > 0 ? turnos.Max(t => t.Id) + 1 : 1;
    var turnoGuardado = nuevoTurno with { Id = idTurno };

    turnos.Add(turnoGuardado);
    return Results.Created($"/api/turnos/{idTurno}", turnoGuardado);
});

Console.WriteLine("=== SERVIDOR RESTAURANTE (BACKEND - CONSOLA) ===");
Console.WriteLine("Escuchando en: http://localhost:5000");
app.Run("http://localhost:5000");

// --- DEFINICIONES DE TIPOS (AL FINAL DEL ARCHIVO) ---

internal record Empleado(int Id, string Nombre, string Cargo);
internal record Turno(int Id, int IdEmpleado, DateTime FechaInicio, DateTime FechaFin);
internal record EmpleadoConTurnos(Empleado Empleado, List<Turno> Turnos);
internal record EmpleadoDTO(Empleado Datos, List<Turno> Turnos);