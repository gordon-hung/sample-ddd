using MediatR;

namespace SampleDomainDrivenDesign.Application.Announcement.Deleted;

public record DeletedAnnouncementCommand(
	Guid Id
) : IRequest;