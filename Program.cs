
using rentcart.Repository;
using rentcart.Screens;
using rentcart.service;
using rentcart.models;
using rentcart.connection;

Directory.CreateDirectory("Database");

var db = new AppDbContext(@"C:\PROYECTO\rentcart\Database\vehiculoscase.db");
var vehiculoRepository = new vehiculoRepository(db);
var vehiculoService = new VehiculoService(vehiculoRepository);

var screen = new MainScreen(vehiculoService);
screen.ShowUI();