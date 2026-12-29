using Unova.Contracts;
using Unova.Contracts.DTOs.Read;

namespace Unova.Web.Components.Pages.Admin;

public partial class Bookings
{
    //El 0 es el filtro vacio y tambien BookingRules.CANCELLED, por eso el filtro usa sus propios valores
    private Dictionary<int, string> States => new() { [1] = Texts.Get("Booking.Active"), [2] = Texts.Get("Booking.Expired"), [3] = Texts.Get("Booking.Cancelled") };

    private int state;

    private static int State(BookingReadDto x) => x.Status switch
    {
        BookingRules.ACTIVE => 1,
        BookingRules.EXPIRED => 2,
        _ => 3,
    };
}
