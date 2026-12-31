using System.Text.Json.Serialization;

namespace SampleDomainDrivenDesign.WebApi.Controllers.Announcement.ViewModels;

public record AnnouncementUpdateViewModel(
	string Title,
	string Content,
	[property: JsonRequired] DateTimeOffset PublishAt,
	DateTimeOffset? ExpireAt,
	[property: JsonRequired] bool IsDraft);