namespace ClinicBooking.Domain;

public sealed record SessionTicket(Guid Token, string DisplayName, string Role);
