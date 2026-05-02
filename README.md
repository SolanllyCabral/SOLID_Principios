# SOLID Principios — C# Console App

Proyecto de consola en C# que demuestra los **5 principios SOLID** aplicados en un solo proyecto.

## Principios implementados

| # | Sigla | Principio | Archivo |
|---|-------|-----------|---------|
| 1 | SRP | Responsabilidad Única | `SRP/PedidoService.cs` |
| 2 | OCP | Abierto/Cerrado | `OCP/CalculadoraDeDescuentos.cs` |
| 3 | LSP | Sustitución de Liskov | `LSP/Vehiculo.cs` |
| 4 | ISP | Segregación de Interfaces | `ISP/Empleado.cs` |
| 5 | DIP | Inversión de Dependencias | `DIP/EnvioDeCorreo.cs` |

## Requisitos

- .NET 8.0 SDK o superior
- Visual Studio 2022 / VS Code / Rider

## Cómo ejecutar

```bash
cd SOLID_Principios
dotnet run
```

## Estructura del proyecto

```
SOLID_Principios/
├── Program.cs              ← Punto de entrada, demuestra los 5 principios
├── SRP/
│   └── PedidoService.cs    ← Tres clases con una sola responsabilidad c/u
├── OCP/
│   └── CalculadoraDeDescuentos.cs  ← Interfaz IDescuento + implementaciones
├── LSP/
│   └── Vehiculo.cs         ← Clase base + subclases sustituibles
├── ISP/
│   └── Empleado.cs         ← Interfaces segregadas por tipo de empleado
└── DIP/
    └── EnvioDeCorreo.cs    ← Inyección de dependencia por interfaz
```

---
Instituto Tecnológico de las Américas — Tarea Unidad 1
