using MediatR;

namespace SampleDomainDrivenDesign.Application.Announcement.Published;

public record PublishedAnnouncementCommand(
	Guid Id
) : IRequest;