using System;


Telefono telefono = new Telefono("Samsung", "Galaxy S23");
Laptop laptop = new Laptop("HP", "Spectre", 85);


Console.WriteLine("=== ESTADO INICIAL DE LOS DISPOSITIVOS ===");
telefono.MostrarEstado();
laptop.MostrarEstado();

Console.WriteLine("=== ENCENDIENDO DISPOSITIVOS ===");
telefono.Encender();
laptop.Encender();

Console.WriteLine("\n=== ESTADO DESPUES DE ENCENDER ===");
telefono.MostrarEstado();
laptop.MostrarEstado();

Console.WriteLine("=== APAGANDO DISPOSITIVOS ===");
telefono.Apagar();
laptop.Apagar();

Console.WriteLine("\n=== ESTADO FINAL ===");
telefono.MostrarEstado();
laptop.MostrarEstado();

Console.WriteLine("Presione cualquier tecla para salir..");
Console.ReadKey();
