# Lista de empleados

Aplicacion de consola en C# que administra empleados y departamentos mediante SQLite.

## Requisitos

- .NET SDK 10
- Windows con soporte para consolas interactivas

## Ejecutar

Desde la carpeta del proyecto:

```powershell
dotnet run
```

## Funciones

- Ver empleados
- Agregar empleados
- Actualizar empleados
- Eliminar empleados
- Salir

## Base de datos

La aplicacion utiliza `Database/empleados .db`, que contiene las tablas `empleado` y `departamento`.

Si se crea o cambia la base de datos, `Database/consulta.sql` contiene la estructura y los datos iniciales de ejemplo.

## Operaciones con ADO.NET

El proyecto usa `Microsoft.Data.Sqlite` y parametros SQL para evitar modificar datos sin control.

Ejemplo de consulta:

```csharp
command.CommandText = """
    SELECT e.id_empleado, e.nombre, e.cargo, e.horario,
           d.nombre_departamento
    FROM empleado e
    INNER JOIN departamento d
      ON e.id_departamento = d.id_departamento;
    """;
```

Ejemplo de actualizacion:

```csharp
command.CommandText = """
    UPDATE empleado
    SET nombre = @nombre,
        cargo = @cargo,
        horario = @horario,
        id_departamento = @id_departamento
    WHERE id_empleado = @id;
    """;

command.Parameters.AddWithValue("@nombre", "Carlos Mendoza");
command.Parameters.AddWithValue("@cargo", "Contador Senior");
command.Parameters.AddWithValue("@horario", "08:00 AM - 04:00 PM");
command.Parameters.AddWithValue("@id_departamento", 4);
command.Parameters.AddWithValue("@id", 4);

int filasActualizadas = command.ExecuteNonQuery();
```
