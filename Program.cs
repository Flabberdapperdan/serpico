using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<SerpicoDb>(opt => opt.UseInMemoryDatabase("Serpico"));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.DocumentName = "SerpicoAPI";
    config.Title = "SerpicoAPI v1";
    config.Version = "v1";
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi(config =>
    {
        config.DocumentTitle = "SerpicoAPI v1 Documentation";
        config.Path = "/swagger";
        config.DocumentPath = "/swagger/{documentName}/swagger.json";
        config.DocExpansion = "list";
    });
}

app.MapGet("/", () => "Hello World!").WithTags("Root");

var alPacino = app.MapGroup("/al-pacino").WithTags("Al Pacinos");

alPacino.MapGet("/", GetAllAlPacinos);
alPacino.MapGet("/{id}", GetAlPacinoById);
alPacino.MapPost("/", CreateAlPacino);

app.Run();

static async Task<IResult> GetAllAlPacinos(SerpicoDb db)
{
    var alPacinos = await db.AlPacinos.ToListAsync();
    return TypedResults.Ok(await db.AlPacinos.Where(x => x.Name != null).Select(x => new AlPacinoDTO(x)).ToListAsync());
}

static async Task<IResult> GetAlPacinoById(SerpicoDb db, int id)
{
    var alPacino = await db.AlPacinos.FindAsync(id);
    return alPacino is not null ? TypedResults.Ok(new AlPacinoDTO(alPacino)) : TypedResults.NotFound();
}

static async Task<IResult> CreateAlPacino(SerpicoDb db, AlPacino alPacino)
{
    db.AlPacinos.Add(alPacino);
    await db.SaveChangesAsync();
    return TypedResults.Created($"/al-pacino/{alPacino.Id}", new AlPacinoDTO(alPacino));
}
