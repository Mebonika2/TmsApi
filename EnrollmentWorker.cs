public class EnrollmentWorker
{
    private readonly IServiceScopeFactory _scopeFactory;

    // ✅ Correct: Singleton only holds a factory, not the scoped service
    public EnrollmentWorker(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public void ProcessBatch()
    {
        // Create a short-lived scope for each batch operation
        using var scope = _scopeFactory.CreateScope();
        var enrollmentService = scope.ServiceProvider.GetRequiredService<IEnrollmentService>();

        var result = enrollmentService.EnrollAsync("batch-student", "BATCH-101").Result;
        Console.WriteLine($"Processed {result.Id}");
    }
}