using HotelArtichaut.ApiClient.Models;
using HotelArtichaut.Desktop.Models;

namespace HotelArtichaut.Desktop.Tests;

[TestClass]
public class BookingRowTests
{
    [TestMethod]
    public void FromBooking_CompleteBooking_FormatsNameRoomsAndStatus()
    {
        Booking booking = new Booking(1028, "Julie", "Martin", new DateOnly(2026, 12, 23), new DateOnly(2026, 12, 25),
            "CONFIRMED", "SUCCESSFUL", 240, null, false, [new BookingRoom(2, "102", 1, "Standard", 2)], []);

        BookingRow row = BookingRow.FromBooking(booking);

        Assert.AreEqual("J. Martin", row.Client);
        Assert.AreEqual("102", row.Rooms);
        Assert.AreEqual("Confirmée", row.Status);
    }

    [TestMethod]
    public void FromBooking_NoFirstnameAndNoRoom_DoesNotCrash()
    {
        Booking booking = new Booking(1029, "", "Dubois", new DateOnly(2026, 12, 23), new DateOnly(2026, 12, 26),
            "ROOM_ASSIGNED", "SUCCESSFUL", 360, null, false, [], []);

        BookingRow row = BookingRow.FromBooking(booking);

        Assert.AreEqual("Dubois", row.Client);
        Assert.AreEqual("—", row.Rooms);
        Assert.AreEqual("Chambre attribuée", row.Status);
    }
}