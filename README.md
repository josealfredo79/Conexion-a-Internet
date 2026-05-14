# Conexion-a-Internet

Este proyecto es una aplicación de escritorio en C# (.NET 8, Windows Forms) que permite conectarse a una base de datos MySQL en la nube y visualizar información de estudiantes.

## Características

- Conexión a base de datos MySQL remota (soporta servicios gratuitos como FreeSQLDatabase, PlanetScale, etc.)
- Visualización de registros de la tabla `students` en un DataGridView
- Manejo de errores de conexión y consultas
- Interfaz gráfica amigable y moderna
- Código organizado y fácil de mantener

## Estructura de la base de datos

La tabla principal utilizada es `students` con la siguiente estructura:

| Campo         | Tipo           | Descripción                       |
|-------------- |---------------|-----------------------------------|
| idPrimaria    | int(11)       | Clave primaria, auto-incremental  |
| first_name    | varchar(60)   | Nombre del estudiante             |
| last_name     | varchar(60)   | Apellido del estudiante           |
| emailÍndice   | varchar(120)  | Correo electrónico                |
| phone         | varchar(20)   | Teléfono (opcional)               |
| birth_date    | date          | Fecha de nacimiento               |
| career_idÍndice| int(11)      | ID de carrera                     |
| semester      | tinyint(4)    | Semestre actual                   |
| gpa           | decimal(4,2)  | Promedio general                  |
| statusÍndice  | enum(...)     | Estado del estudiante             |
| created_at    | timestamp     | Fecha de creación                 |
| updated_at    | timestamp     | Fecha de actualización            |

## Requisitos

- .NET 8 SDK
- Visual Studio 2022 o superior
- Paquete NuGet: `MySql.Data`
- Acceso a una base de datos MySQL remota

## Configuración de la conexión

Edita los siguientes parámetros en el código para conectar con tu base de datos:

```csharp
string server = "sql5.freesqldatabase.com";
string port = "3306";
string database = "sql5826873";
string user = "sql5826873";
string password = "2wYY4eRGqf";
```

## Uso

1. Clona este repositorio:
   ```sh
   git clone https://github.com/josealfredo79/Conexion-a-Internet.git
   ```
2. Abre la solución en Visual Studio.
3. Restaura los paquetes NuGet si es necesario.
4. Ejecuta la aplicación.
5. Haz clic en "Conectar" para probar la conexión.
6. Haz clic en "Ver Estudiantes" para visualizar los registros de la tabla `students`.

## Créditos

Desarrollado por **Jose Alfredo**

Contacto: roman_pery@hotmail.com

---

¡Contribuciones y sugerencias son bienvenidas!
