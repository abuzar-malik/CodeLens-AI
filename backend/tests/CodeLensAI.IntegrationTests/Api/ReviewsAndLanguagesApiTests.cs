using System.Net;
using System.Net.Http.Json;
using CodeLensAI.Api.DTOs;

namespace CodeLensAI.IntegrationTests.Api;

public class ReviewsAndLanguagesApiTests : IClassFixture<CodeLensApiFactory>
{
    private readonly HttpClient _client;

    public ReviewsAndLanguagesApiTests(CodeLensApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetLanguages_ReturnsJavaAsEnabledPhase1Language()
    {
        var response = await _client.GetAsync("/api/languages");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var languages = await response.Content.ReadFromJsonAsync<List<LanguageDto>>();
        Assert.NotNull(languages);
        var java = Assert.Single(languages, l => l.Key == "java");
        Assert.True(java.IsEnabled);
        Assert.Equal(1, java.Phase);
    }

    [Fact]
    public async Task ReviewLifecycle_CreateRetrieveListAndDelete_WorksEndToEnd()
    {
        var createPayload = new CreateReviewRequestDto
        {
            LanguageKey = "java",
            FileName = "OrderService.java",
            SourceCode = """
                import java.sql.Connection;
                import java.sql.Statement;

                public class OrderService {
                    private static final String API_TOKEN = "hardcoded-token-999";
                    public void deleteOrder(Connection conn, String id) throws Exception {
                        Statement st = conn.createStatement();
                        st.executeUpdate("DELETE FROM orders WHERE id = '" + id + "'");
                    }
                }
                """
        };

        var createResponse = await _client.PostAsJsonAsync("/api/reviews", createPayload);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ReviewReportResponseDto>();
        Assert.NotNull(created);
        Assert.Equal("java", created.LanguageKey);
        Assert.Equal("OrderService.java", created.FileName);
        Assert.True(created.Issues.Count >= 2);

        var getResponse = await _client.GetAsync($"/api/reviews/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var fetched = await getResponse.Content.ReadFromJsonAsync<ReviewReportResponseDto>();
        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched.Id);

        var listResponse = await _client.GetAsync("/api/reviews");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        var paged = await listResponse.Content.ReadFromJsonAsync<PagedReviewsResponseDto>();
        Assert.NotNull(paged);
        Assert.Contains(paged.Items, r => r.Id == created.Id);

        var deleteResponse = await _client.DeleteAsync($"/api/reviews/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getAfterDelete = await _client.GetAsync($"/api/reviews/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);
    }

    [Fact]
    public async Task CreateReview_UnsupportedLanguage_ReturnsBadRequest()
    {
        var payload = new CreateReviewRequestDto
        {
            LanguageKey = "python",
            FileName = "app.py",
            SourceCode = "print('hello')"
        };

        var response = await _client.PostAsJsonAsync("/api/reviews", payload);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
