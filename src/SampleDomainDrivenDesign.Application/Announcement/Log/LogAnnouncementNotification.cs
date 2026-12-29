using SampleDomainDrivenDesign.Domain.Announcement;
using MediatR;

namespace SampleDomainDrivenDesign.Application.Announcement.Log;

public record LogAnnouncementNotification(
	Guid Id,
	Guid AnnouncementId,
	AnnouncementStatus Status,
	DateTimeOffset LogdAt) : INotification;