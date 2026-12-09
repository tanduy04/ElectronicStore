using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Reviews;

public class QuestionAndAnswerTests(ApiFactory factory) : IntegrationTest(factory)
{
    private async Task<HttpClient> StaffAsync() => await LoginAsync((await Data.EmployeeAsync()).Account);

    [Fact]
    public async Task Staff_create_update_and_delete_a_question()
    {
        var client = await StaffAsync();

        var created = await client.PostAsJsonAsync("api/QuestionAndAnswer",
            new { question = "  Giao hàng bao lâu? ", answer = " 2 ngày " });
        var id = await WithDbAsync(db => db.QuestionAndAnswers.Select(q => q.Id).SingleAsync());
        var updated = await client.PutAsJsonAsync($"api/QuestionAndAnswer/{id}",
            new { question = "Giao hàng mất bao lâu?", answer = "1–2 ngày" });
        var detail = await ReadJsonAsync(await Client.GetAsync($"api/QuestionAndAnswer/{id}"));
        var deleted = await client.DeleteAsync($"api/QuestionAndAnswer/{id}");

        Assert.Equal("Question created successfully.", await ReadMessageAsync(created));
        Assert.Equal("Question updated successfully.", await ReadMessageAsync(updated));
        Assert.Equal("Giao hàng mất bao lâu?", detail.GetProperty("question").GetString());
        Assert.Equal("Question deleted successfully.", await ReadMessageAsync(deleted));
        var all = await ReadJsonAsync(await Client.GetAsync("api/QuestionAndAnswer/GetAll"));
        Assert.Equal(0, all.GetArrayLength());
    }

    [Fact]
    public async Task Created_question_is_trimmed_and_listed_without_internal_fields()
    {
        var client = await StaffAsync();
        await client.PostAsJsonAsync("api/QuestionAndAnswer", new { question = "  Đổi trả? ", answer = " 7 ngày " });

        var item = (await ReadJsonAsync(await Client.GetAsync("api/QuestionAndAnswer/GetAll")))[0];

        Assert.Equal("Đổi trả?", item.GetProperty("question").GetString());
        Assert.Equal("7 ngày", item.GetProperty("answer").GetString());
        Assert.False(item.TryGetProperty("isDeleted", out _));
    }

    [Fact]
    public async Task Blank_question_is_rejected_and_anonymous_cannot_create()
    {
        var client = await StaffAsync();

        var blank = await client.PostAsJsonAsync("api/QuestionAndAnswer", new { question = "", answer = "" });
        var anonymous = await Client.PostAsJsonAsync("api/QuestionAndAnswer", new { question = "Q", answer = "A" });

        await AssertValidationErrorAsync(blank, "Question", "Answer");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
    }

    [Fact]
    public async Task Missing_question_returns_404()
    {
        var response = await Client.GetAsync("api/QuestionAndAnswer/999");

        await AssertErrorAsync(response, HttpStatusCode.NotFound, "QuestionAndAnswer.NotFound");
    }
}
