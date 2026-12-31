using System.Net;
using System.Net.Http.Json;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace SampleDomainDrivenDesign.IntegrationTests.Announcement;

public class RequiredFieldTests
{
	private const string Item = "/api/Announcement/7d0f1f0e-6a0b-4c8e-9d55-0c6a5d1f3b11";

	public static TheoryData<string, string, object> MissingFields => new()
	{
		{ "POST", "/api/Announcement", new { title = "title", content = "content", isDraft = true } },
		{ "POST", "/api/Announcement", new { title = "title", content = "content", publishAt = DateTimeOffset.UnixEpoch } },
		{ "PUT", Item, new { title = "title", content = "content", isDraft = true } },
		{ "PUT", Item, new { title = "title", content = "content", publishAt = DateTimeOffset.UnixEpoch } },
		{ "POST", $"{Item}/pending", new { title = "title", content = "content" } },
	};

	[Theory]
	[MemberData(nameof(MissingFields), DisableDiscoveryEnumeration = true)]
	public async Task MissingField_ShouldReturnBadRequest_WithoutSendingACommand(string method, string path, object body)
	{
		var mediator = Substitute.For<IMediator>();
		using var web = new WebApiApplicationTests(builder => builder.ConfigureServices(services => services.AddTransient(_ => mediator)));
		using var client = web.CreateDefaultClient();
		using var request = new HttpRequestMessage(new HttpMethod(method), path) { Content = JsonContent.Create(body) };

		using var response = await client.SendAsync(request);

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.Empty(mediator.ReceivedCalls());
	}
}
