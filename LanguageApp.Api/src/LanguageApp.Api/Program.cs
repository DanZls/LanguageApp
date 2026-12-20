using LanguageApp.Api;
using LanguageApp.Api.Endpoints;
using LanguageApp.Application;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using LanguageApp.Infrastructure;
using LanguageApp.Infrastructure.PostgreSql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database", tags: ["db"]);
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddPostgreSqlPersistence(builder.Configuration);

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
