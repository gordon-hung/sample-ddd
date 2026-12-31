using System.Text.Json.Serialization;

namespace SampleDomainDrivenDesign.WebApi.Controllers.Announcement.ViewModels;

public record AnnouncementCreateViewModel(
	string Title,
	string Content,
	[property: JsonRequired] DateTimeOffset PublishAt,
	DateTimeOffset? ExpireAt,
	[property: JsonRequired] bool IsDraft);