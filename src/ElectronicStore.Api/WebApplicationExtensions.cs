using ElectronicStore.Api.Observability;
using ElectronicStore.Api.Security;
using ElectronicStore.Application.Abstractions.Chat;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Api;

public static class WebApplicationExtensions
{
    /// <summary>Checks every settings section now, before the database is touched.</summary>
    public static WebApplication ValidateSettings(this WebApplication app)
    {
        app.Services.GetRequiredService<IStartupValidator>().Validate();
        return app;
    }

    public static WebApplication UsePresentation(this WebApplication app)
    {
        app.UseForwardedHeaders();
        app.UseRequestLogging();
        app.UseExceptionHandler();
        // Gives empty error responses (401, 403, unknown routes) the same body as every other error.
        app.UseStatusCodePages();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseCors(SecurityExtensions.CorsPolicy);
        app.UseStaticFiles();
        app.UseSession();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();
        app.MapControllers();
        app.MapHealthEndpoints();

        return app;
    }

    /// <summary>The chatbot is optional: the API still starts when Qdrant is unreachable.</summary>
    public static async Task InitializeChatbotAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var knowledgeBase = scope.ServiceProvider.GetRequiredService<IVectorStore>();

        try
        {
            await knowledgeBase.EnsureCreatedAsync(app.Lifetime.ApplicationStopping);
            app.Logger.LogInformation("Qdrant collection is ready");
        }
        catch (Exception exception)
        {
            app.Logger.LogWarning("Could not initialize the Qdrant collection, the chatbot is unavailable: {Error}", exception.Message);
        }
    }
}
