namespace HotelManager.Data;

/// <summary>The person who stays in a room.</summary>
public sealed record Guest(string FirstName, string LastName, string Gender, string IdNumber)
{
    public string FullName => $"{FirstName} {LastName}".Trim();
}

/// <summary>One guest in one room. The room is free again on the day of check-out.</summary>
public sealed record Stay(long Id, Guest Guest, int Room, decimal Price, DateOnly CheckIn, DateOnly CheckOut);
