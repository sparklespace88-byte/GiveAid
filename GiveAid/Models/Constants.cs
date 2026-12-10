namespace GiveAid.Models;

// Role names stored in the Roles table and used by the authorization policies.
public static class Roles
{
    public const string Admin = "Admin";
    public const string Member = "Member";
}

// Scheme names used for third-party sign-in.
public static class ExternalAuthSchemes
{
    // The Google handler registered in Program.cs.
    public const string Google = "Google";

    // Short-lived cookie that carries the Google result back to AccountController.
    public const string Cookie = "External";
}

public static class DonationStatuses
{
    public const string Pending = "Pending";
    public const string Succeeded = "Succeeded";
    public const string Failed = "Failed";
    public const string Refunded = "Refunded";

    public static readonly string[] All = [Pending, Succeeded, Failed, Refunded];
}

public static class ProgrammeStatuses
{
    public const string Upcoming = "Upcoming";
    public const string Ongoing = "Ongoing";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = [Upcoming, Ongoing, Completed, Cancelled];
}

public static class InterestStatuses
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = [Pending, Confirmed, Cancelled];
}

public static class QueryStatuses
{
    public const string Open = "Open";
    public const string InProgress = "In Progress";
    public const string Resolved = "Resolved";
    public const string Closed = "Closed";

    public static readonly string[] All = [Open, InProgress, Resolved, Closed];
}

public static class InvitationStatuses
{
    public const string Pending = "Pending";
    public const string Accepted = "Accepted";
    public const string Declined = "Declined";

    public static readonly string[] All = [Pending, Accepted, Declined];
}

public static class CauseCategories
{
    public const string Children = "Children";
    public const string Education = "Education";
    public const string Disabled = "Disabled";
    public const string Women = "Women";
    public const string Youth = "Youth";
    public const string Elderly = "Elderly";

    public static readonly string[] All = [Children, Education, Disabled, Women, Youth, Elderly];
}
