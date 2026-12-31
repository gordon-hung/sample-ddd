using System.Text.Json.Serialization;

namespace SampleDomainDrivenDesign.WebApi.Controllers.Announcement.ViewModels;

public record AnnouncementSetPendingViewModel(
	string Title,
	string Content,
	[property: JsonRequired] DateTimeOffset PublishAt,
	DateTimeOffset? ExpireAt);