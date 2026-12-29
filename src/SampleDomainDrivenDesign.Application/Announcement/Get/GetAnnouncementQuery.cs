using SampleDomainDrivenDesign.Domain.Announcement;
using MediatR;

namespace SampleDomainDrivenDesign.Application.Announcement.Get;

public record GetAnnouncementQuery(
	Guid Id) : IRequest<AnnouncementEntity?>;