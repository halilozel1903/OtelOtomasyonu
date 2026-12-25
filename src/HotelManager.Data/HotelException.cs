namespace HotelManager.Data;

/// <summary>A problem that the user can solve. The message is shown as it is.</summary>
public sealed class HotelException(string message) : Exception(message);
