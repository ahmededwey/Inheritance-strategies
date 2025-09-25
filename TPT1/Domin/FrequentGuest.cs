public class FrequentGuest : Guest
{
    public int LoyaltyPoints { get; set; } = 0;
    public string? MembershipLevel { get; set; } // Silver, Gold, Platinum
    public DateTime? LastStayDate { get; set; }
}
