using MediatR;

namespace SampleDomainDrivenDesign.Application.Announcement.Archived;

public record ArchivedAnnouncementCommand(
	Guid Id
) : IRequest;