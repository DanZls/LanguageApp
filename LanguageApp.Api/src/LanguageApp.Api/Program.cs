using LanguageApp.Api.Endpoints;
using LanguageApp.Application;
using LanguageApp.Infrastructure;
using LanguageApp.Infrastructure.SqlServer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Database provider: "Database:Provider" in configuration (defaults to SqlServer).
// To support another database, add a LanguageApp.Infrastructure.<Provider> project with its own
// Add<Provider>Persistence extension (and migrations) and add a case here.
string databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
switch (databaseProvider) {
	case "SqlServer":
		builder.Services.AddSqlServerPersistence(builder.Configuration);
		break;
	default:
		throw new InvalidOperationException($"Unsupported database provider '{databaseProvider}'.");
}

builder.Services.AddCors(options => {
	options.AddPolicy("FrontendDev", policy => {
		policy
			.WithOrigins(builder.Configuration["FrontendOrigin"]!)
			.AllowAnyHeader()
			.AllowAnyMethod();
			// .AllowCredentials(); // for cookies/auth credentials
	});
});

var app = builder.Build();

app.UseCors("FrontendDev");

if (app.Environment.IsDevelopment()) {
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.MapHealthChecks("/health");
app.MapTranslationEndpoints();
app.MapUserEndpoints();
app.MapTechEndpoints();

app.Run();
