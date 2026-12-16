using LanguageApp.Api;
using LanguageApp.Api.Endpoints;
using LanguageApp.Application;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using LanguageApp.Infrastructure;
using LanguageApp.Infrastructure.PostgreSql;
using LanguageApp.Infrastructure.SqlServer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database", tags: ["db"]);
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Database provider: "Database:Provider" in configuration, "SqlServer" (Azure SQL, default) or "PostgreSql" (Neon).
// To support another database, add a LanguageApp.Infrastructure.<Provider> project with its own
// Add<Provider>Persistence extension (and migrations) and add a case here.
string databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
switch (databaseProvider) {
	case "SqlServer":
		builder.Services.AddSqlServerPersistence(builder.Configuration);
		break;
	case "PostgreSql":
		builder.Services.AddPostgreSqlPersistence(builder.Configuration);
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

// Liveness only, so a sleeping/slow database never marks the app itself as down
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false });
// Database health: connectivity, which provider, latency
app.MapHealthChecks("/health/db", new HealthCheckOptions {
	Predicate = check => check.Tags.Contains("db"),
	ResponseWriter = (context, report) => {
		context.Response.ContentType = "application/json";
		var entry = report.Entries["database"];
		return context.Response.WriteAsJsonAsync(new { status = report.Status.ToString(), description = entry.Description, data = entry.Data });
	},
});
app.MapTranslationEndpoints();
app.MapUserEndpoints();

app.Run();
