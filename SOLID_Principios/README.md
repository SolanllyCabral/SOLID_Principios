# Aplicación de los Principios SOLID en C#

Este proyecto fue realizado como práctica de la Unidad 1, con el objetivo de analizar ejemplos de código que no cumplen con los principios SOLID y proponer una solución corregida para cada caso.

El proyecto está desarrollado en C# y contiene ejemplos prácticos aplicando los cinco principios SOLID:

- SRP: Principio de Responsabilidad Única
- OCP: Principio de Abierto/Cerrado
- LSP: Principio de Sustitución de Liskov
- ISP: Principio de Segregación de Interfaces
- DIP: Principio de Inversión de Dependencias

---

## Objetivo del proyecto

El objetivo principal de este proyecto es demostrar cómo aplicar los principios SOLID para mejorar la organización, mantenimiento y escalabilidad del código.

Cada ejemplo presenta una problemática común en programación orientada a objetos y una solución aplicando el principio correspondiente.

---

## Principios aplicados

### 1. SRP - Principio de Responsabilidad Única

Este principio establece que una clase debe tener una sola responsabilidad o una sola razón para cambiar.

En el ejemplo, la clase `Pedido` tenía varias responsabilidades: crear pedidos, enviar pedidos e imprimir facturas. Para corregirlo, se separaron estas responsabilidades en diferentes clases:

- `Pedido`
- `PedidoService`
- `EnvioPedidoService`
- `FacturaService`

---

### 2. OCP - Principio de Abierto/Cerrado

Este principio establece que una clase debe estar abierta para extensión, pero cerrada para modificación.

En el ejemplo, la clase `CalculadoraDeDescuentos` calculaba descuentos usando condiciones `if` y `else if`. Para corregirlo, se creó una interfaz `IDescuento` y diferentes clases para cada tipo de descuento:

- `DescuentoRegular`
- `DescuentoPremium`
- `DescuentoVip`

De esta forma, se pueden agregar nuevos descuentos sin modificar la calculadora principal.

---

### 3. LSP - Principio de Sustitución de Liskov

Este principio establece que una clase hija debe poder sustituir a su clase padre sin alterar el comportamiento esperado del programa.

En el ejemplo, no todos los vehículos tenían las mismas características. Por eso, se separó el comportamiento general de conducir del comportamiento específico de abrir maletero.

Clases e interfaces utilizadas:

- `IVehiculo`
- `IVehiculoConMaletero`
- `Bicicleta`
- `Coche`

---

### 4. ISP - Principio de Segregación de Interfaces

Este principio establece que una clase no debe estar obligada a implementar métodos que no necesita.

En el ejemplo, una interfaz general llamada `ITrabajo` obligaba a implementar métodos como trabajar, descansar y comer. Para corregirlo, se dividió en interfaces más pequeñas:

- `ITrabajador`
- `IDescansador`
- `IComedor`

Así, cada clase implementa únicamente las interfaces que necesita.

---

### 5. DIP - Principio de Inversión de Dependencias

Este principio establece que las clases de alto nivel no deben depender directamente de clases concretas, sino de abstracciones.

En el ejemplo, la clase `EnvioDeCorreo` dependía directamente de `SmtpCliente`. Para corregirlo, se creó la interfaz `IClienteCorreo`, permitiendo que `EnvioDeCorreo` dependa de una abstracción.

Clases e interfaces utilizadas:

- `IClienteCorreo`
- `SmtpCliente`
- `EnvioDeCorreo`

---

## Estructura del proyecto

```text
SolidPractica
│
├── Program.cs
│
├── SRP
│   ├── Pedido.cs
│   ├── PedidoService.cs
│   ├── EnvioPedidoService.cs
│   └── FacturaService.cs
│
├── OCP
│   ├── IDescuento.cs
│   ├── DescuentoRegular.cs
│   ├── DescuentoPremium.cs
│   ├── DescuentoVip.cs
│   └── CalculadoraDeDescuentos.cs
│
├── LSP
│   ├── IVehiculo.cs
│   ├── IVehiculoConMaletero.cs
│   ├── Bicicleta.cs
│   └── Coche.cs
│
├── ISP
│   ├── ITrabajador.cs
│   ├── IDescansador.cs
│   ├── IComedor.cs
│   ├── Programador.cs
│   └── Gerente.cs
│
└── DIP
    ├── IClienteCorreo.cs
    ├── SmtpCliente.cs
    └── EnvioDeCorreo.cs