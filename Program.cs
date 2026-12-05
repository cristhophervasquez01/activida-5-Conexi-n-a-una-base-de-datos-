using ProyectoTarea.Services;
using ProyectoTarea.Screens;
using ProyectoTarea.Connection;

class Program {
  public static void Main() {
    try {
      string dbPath = FindDatabasePath();
      var database = new Database(dbPath);
      var gestorService = new GestorService(database);
      var mainScreen = new MainScreen(gestorService);
      mainScreen.ShowUI();
    }
    catch (Exception exception) {
      Console.ForegroundColor = ConsoleColor.Red;
      Console.WriteLine($"Error al iniciar la aplicación: {exception.Message}");
      Console.ResetColor();
    }
  }

  private static string FindDatabasePath() {
    foreach (string startPath in new[] {
      Directory.GetCurrentDirectory(),
      AppContext.BaseDirectory
    }) {
      var directory = new DirectoryInfo(startPath);

      while (directory is not null) {
        string candidate = Path.Combine(directory.FullName, "Database", "empleados .db");
        if (File.Exists(candidate)) {
          return candidate;
        }

        directory = directory.Parent;
      }
    }

    throw new FileNotFoundException(
      "No se encontró Database/empleados .db. Ejecuta el proyecto desde la carpeta raíz o restaura la base de datos."
    );
  }
}