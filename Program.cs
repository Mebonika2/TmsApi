using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
var builder = WebApplication.CreateBuilder(args);

// Optional: DI validation (helps catch captive dependencies)
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

// Authentication (from Session 1)
builder.Services
    .AddAuthentication("Training")
    .AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>("Training", null);

builder.Services.AddAuthorization();

// ✅ Correct scoped registration for EnrollmentService
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

// If you still have EnrollmentWorker, it must use IServiceScopeFactory (fixed version)
// builder.Services.AddSingleton<EnrollmentWorker>();   // only if fixed (using IServiceScopeFactory)

// Options pattern (Exercise 3)
builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart();

var app = builder.Build();

// Middleware pipeline (keep as from Session 1)
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseExceptionHandler("/error");
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Your protected endpoint from Session 1
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
}))
.RequireAuthorization();

// Temporary test endpoints for Exercise 4 (structured logging)
app.MapPost("/test/enroll/{studentId}/{courseCode}", async (IEnrollmentService svc, string studentId, string courseCode) =>
{
    var result = await svc.EnrollAsync(studentId, courseCode);
    return Results.Ok(result);
});

app.MapGet("/test/enrollment/{id}", async (IEnrollmentService svc, string id) =>
{
    var result = await svc.GetByIdAsync(id);
    return result is null ? Results.NotFound() : Results.Ok(result);
});

app.MapDelete("/test/enrollment/{id}", async (IEnrollmentService svc, string id) =>
{
    var deleted = await svc.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();