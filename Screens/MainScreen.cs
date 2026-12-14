using rentcart.models;
using rentcart.service;
using Spectre.Console;

namespace rentcart.Screens;

public class MainScreen(VehiculoService vehiculoService) {
  private readonly VehiculoService _vehiculoService = vehiculoService;

  /// <summary>
  /// Opciones de mi menú, que tendrá un texto que represetna la opción y un número que representa la posición de la opción.
  /// </summary>
  private readonly (string Text, int Value)[] choices = [
    ("1. Ver carros", 1),
    ("2. Eliminar carro", 2),
    ("3. Agregar un carro", 3),
    ("4. Actualizar un carro", 4),
    ("5. Salir", 0),
  ];


  public void ShowUI() {
    AnsiConsole.Clear();

    // Un banner de texto grande
    var figlet = new FigletText("RENT CART") {
      Color = Color.Red,
      Justification = Justify.Center
    };

    AnsiConsole.Write(figlet);

    // Bucle que muestra el menú de opciones de la aplicación.
    while (true) {
      var prompt = new SelectionPrompt<(string Text, int Value)>()
      .Title("Indica una acción a realizar:")
      .AddChoices(choices)
      .HighlightStyle("Green")
      .WrapAround()
      .UseConverter(c => $"{c.Text}");

      var option = AnsiConsole.Prompt(prompt);

      List<Vehiculo> books = _vehiculoService.FindAll();

      switch (option.Value) {
        case 1:
          AnsiConsole.Clear();
          if (!_vehiculoService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]¡NO hay vehiculos disponibles![/]");
            break;
          }

          var table = new Table();
          table.AddColumn("Id");
          table.AddColumn("Típo");
          table.AddColumn("MarcaNombre");
          table.AddColumn("Placa");
          table.AddColumn("Lanzamiento");
          var vehiculos = _vehiculoService.FindAll();
          // Inyecto valores a las filas de la tabla
          foreach (Vehiculo vehiculo in vehiculos) {
            table.AddRow(
              vehiculo.Id.ToString(),
              vehiculo.Tipo.ToString(),
              vehiculo.MarcaNombre.ToString(),
              vehiculo.Placa.ToString(),
              vehiculo.Lanzamiento.ToString()
            );
          }

          // Muestro la tabla
          AnsiConsole.Write(table);
          break;

        case 2:
          AnsiConsole.Clear();
          // Si no existe un vehiculo ejecutará este código en la condicional
          if (!_vehiculoService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]¡No hay vehiculos para eliminar![/]");
            break;
          }

          int id = AnsiConsole.Ask<int>("Indica el id que quieres eliminar: ");

          AnsiConsole.WriteLine("");
          var confirmed = AnsiConsole.Confirm("¿Estás seguro?");

          if (confirmed) {
            int deleted = _vehiculoService.Delete(id);

            if (deleted > 0) {
              AnsiConsole.MarkupLine("\n[DarkOliveGreen1_1]Vehiculo eliminado![/]\n");
              break;
            }

            AnsiConsole.MarkupLine("\n[red]Vehiculo no encontrado![/]\n");
          }
          else {
            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");

          }


          break;

        case 3:
          AnsiConsole.Clear();
          string Tipo = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el tipo del vehiculo: [/]");
          string MarcaNombre = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica la MarcaNombre del vehiculo: [/]");
          string Placa = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica la placa: [/]");
          int Lanzamiento= AnsiConsole.Ask<int>("[DarkGoldenrod]Indica el Lanzamiento (dd-mm-yyyy): [/]");

          AnsiConsole.WriteLine("");
          var confirmedCreate = AnsiConsole.Confirm("¿Estás seguro?");

          if (confirmedCreate) {
            var created = _vehiculoService.Create(Tipo, MarcaNombre, Placa, Lanzamiento);

            if (created > 0) {
              AnsiConsole.MarkupLine("\n[DarkOliveGreen1_1] Vehiculo agregado![/]\n");
              break;
            }
          }
          else {
            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
          }
          break;
        case 4:
          AnsiConsole.Clear();
          if (!_vehiculoService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]¡No hay vehiculos para actualizar![/]");
            break;
          }

          int idUpdate = AnsiConsole.Ask<int>("Indica el id que quieres eliminar: ");
          string TipoUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el Tipo del vehiculo: [/]");
          string MarcaNombreUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica la MarcaNombre del vehiculo: [/]");
          string PlacaUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica la placa del vehiculo: [/]");
          int LanzamientoUpdate = AnsiConsole.Ask<int>("[DarkGoldenrod]Indica la fecha de lanzamiento (dd-mm-yyyy): [/]");

          AnsiConsole.WriteLine("");

          var confirmedUpdate = AnsiConsole.Confirm("¿Estás seguro?");

          if (confirmedUpdate) {
            var updated = _vehiculoService.Update(idUpdate, TipoUpdate, MarcaNombreUpdate, PlacaUpdate, LanzamientoUpdate);

            if (updated > 0) {
              AnsiConsole.MarkupLine("\n[DarkOliveGreen1_1]Vehiculo actualizado![/]\n");
              break;
            }
          }
          else {
            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
          }

          break;
        case 0:
          AnsiConsole.Clear();
          AnsiConsole.MarkupLine("[green]Fin de la aplicación.[/]");
          return;
      }
    }
  }
}