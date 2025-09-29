# Pesaje Inteligente

Sistema de gestión de empresas desarrollado en **C# .NET 8**, con **Windows Forms** y **Entity Framework Core**.  
Permite administrar empresas con operaciones CRUD, validaciones automáticas y filtrado de datos.

---

## Tecnologías

- .NET 8.0
- Windows Forms
- Entity Framework Core 8.0
- SQL Server LocalDB
- Patrón **MVC**

---

## Instalación

```bash
# Clonar repositorio
git clone https://github.com/Henry00312/PesajeInteligente.git

# Entrar en la carpeta
cd PesajeInteligente

# Restaurar dependencias
dotnet restore

# Ejecutar la aplicación
dotnet run
```

La base de datos se crea automáticamente en la primera ejecución.  

---

## Estructura del proyecto

```
PesajeInteligente/
├── Models/          # Entidades
├── Controllers/     # Lógica de negocio
├── Views/           # Formularios (Windows Forms)
├── Data/            # Configuración de Entity Framework
└── Program.cs       # Punto de entrada
```

---

## Funcionalidades

- CRUD completo de empresas  
- Filtrado por nombre  
- Validaciones automáticas  
- ⏱Timestamps automáticos  

---

## Requisitos

- .NET 8.0 SDK  
- Visual Studio 2022  
- SQL Server LocalDB  

---

