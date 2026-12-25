using HotelManager.Data;

namespace HotelManager.Data.Tests;

public sealed class HotelDatabaseTests : IDisposable
{
    private static readonly Guest Ada = new("Ada", "Lovelace", "Female", "1");
    private static readonly DateOnly Monday = new(2026, 12, 7);
    private readonly string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
    private readonly HotelDatabase database;

    public HotelDatabaseTests() => database = new HotelDatabase(path);

    public void Dispose() => File.Delete(path);

    [Fact]
    public void OnlyThePasswordOfTheUserSignsIn()
    {
        Assert.False(database.HasUsers());
        database.AddUser("halil", "first-password");
        database.AddUser("guest", "other-password");

        Assert.True(database.HasUsers());
        Assert.True(database.SignIn("Halil", "first-password"));
        Assert.False(database.SignIn("halil", "other-password"));
        Assert.False(database.SignIn("nobody", "first-password"));
    }

    [Fact]
    public void AccountsNeedAFreeNameAndALongPassword()
    {
        database.AddUser("halil", "first-password");

        Assert.Throws<HotelException>(() => database.AddUser("HALIL", "other-password"));
        Assert.Throws<HotelException>(() => database.AddUser("guest", "short"));
        Assert.Throws<HotelException>(() => database.AddUser(" ", "long-enough"));
    }

    [Fact]
    public void ABookingTakesAllOfItsRooms()
    {
        database.Book(Ada, [2, 5], 120.50m, Monday, Monday.AddDays(3));

        Assert.Equal([2, 5], database.TakenRooms(Monday, Monday.AddDays(1)).Order());
        Assert.All(database.Stays(), stay => Assert.Equal(120.50m, stay.Price));
    }

    [Fact]
    public void ARoomIsFreeAgainOnTheDayOfCheckOut()
    {
        database.Book(Ada, [2], 100, Monday, Monday.AddDays(3));

        Assert.Empty(database.TakenRooms(Monday.AddDays(3), Monday.AddDays(4)));
        Assert.Empty(database.TakenRooms(Monday.AddDays(-2), Monday));
        Assert.Equal([2], database.TakenRooms(Monday.AddDays(2), Monday.AddDays(9)));
    }

    [Fact]
    public void ATakenRoomCancelsTheWholeBooking()
    {
        database.Book(Ada, [2], 100, Monday, Monday.AddDays(3));

        Assert.Throws<HotelException>(() => database.Book(Ada, [1, 2], 100, Monday, Monday.AddDays(1)));
        Assert.Single(database.Stays());
    }

    [Fact]
    public void WrongValuesAreRefused()
    {
        Assert.Throws<HotelException>(() => database.Book(Ada, [], 100, Monday, Monday.AddDays(1)));
        Assert.Throws<HotelException>(() => database.Book(Ada, [13], 100, Monday, Monday.AddDays(1)));
        Assert.Throws<HotelException>(() => database.Book(Ada, [1], 100, Monday, Monday));
        Assert.Throws<HotelException>(() => database.Book(Ada with { LastName = "" }, [1], 100, Monday, Monday.AddDays(1)));
    }

    [Fact]
    public void AStayCanMoveToAnotherRoomAndBeDeleted()
    {
        database.Book(Ada, [2], 100, Monday, Monday.AddDays(3));
        var stay = database.Stays().Single();

        database.Update(stay with { Room = 4, CheckOut = Monday.AddDays(5) });
        Assert.Equal([4], database.TakenRooms(Monday, Monday.AddDays(9)));

        database.Delete(stay.Id);
        Assert.Empty(database.TakenRooms(Monday, Monday.AddDays(9)));
    }

    [Theory]
    [InlineData("şük", 1)]
    [InlineData("ÇELİK", 1)]
    [InlineData("ada", 1)]
    [InlineData("", 2)]
    [InlineData("x", 0)]
    public void SearchIgnoresCaseAndAccents(string text, int count)
    {
        database.Book(Ada, [1], 100, Monday, Monday.AddDays(1));
        database.Book(new Guest("Şükran", "Çelik", "", ""), [2], 100, Monday, Monday.AddDays(1));

        Assert.Equal(count, database.Stays(text).Count);
    }
}
