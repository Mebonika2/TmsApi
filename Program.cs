using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// ── SERVICES ──────────────────────────────────────────────────────────────
builder.Services
    .AddAuthentication("Training")
    .AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>(
        "Training", null);

builder.Services.AddAuthorization();

// ── BUILD ──────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── MIDDLEWARE PIPELINE ────────────────────────────────────────────────────

// 1. Custom logging — FIRST (outermost wrapper, sees every request and response)
app.UseMiddleware<RequestLoggingMiddleware>();

// 2. Exception handler — catches crashes from all layers below
app.UseExceptionHandler("/error");

// 3. HTTPS redirection
app.UseHttpsRedirection();

// 4. Routing — matches the request to an endpoint
app.UseRouting();

// 5. Authentication — WHO is the user?
app.UseAuthentication();

// 6. Authorization — WHAT can they access?
app.UseAuthorization();

// 7. Protected endpoint
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode  = "CS-101",
    studentId   = "S-001",
    letterGrade = "A"
}))
.RequireAuthorization();

// ── START SERVER ───────────────────────────────────────────────────────────
app.Run();