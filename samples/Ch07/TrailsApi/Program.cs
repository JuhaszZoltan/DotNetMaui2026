using TrailsApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// A generált URL-ek (például a Location header) kisbetűsek legyenek: /api/trails/9
builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Az útvonalak egy memóriában tárolt listában vannak.
// Singleton: az egész alkalmazásban egyetlen példány, így a felvett útvonal megmarad.
builder.Services.AddSingleton<TrailStore>();

var app = builder.Build();

// Fejlesztési minta: csak HTTP-n fut (http://localhost:5080), mert az Android-emulátor
// nem bízik meg a gép fejlesztői HTTPS-tanúsítványában. Élesben mindig HTTPS kell.

app.MapControllers();

app.Run();
