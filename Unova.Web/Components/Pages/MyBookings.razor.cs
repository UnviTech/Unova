using Unova.Contracts;
using Unova.Contracts.DTOs.Read;

namespace Unova.Web.Components.Pages;

public partial class MyBookings
{
    private List<BookingReadDto> bookings = [];

    private List<BookingReadDto> Active => bookings.Where(x => x.Status == BookingRules.ACTIVE).OrderBy(x => x.PickupDeadline).ToList();
    private List<BookingReadDto> Past => bookings.Where(x => x.Status is not BookingRules.ACTIVE).OrderByDescending(x => x.PickupDeadline).ToList();

    protected override async Task Load() => bookings = await Api.List<BookingReadDto>("api/bookings/me");

    private async Task Cancel(BookingReadDto booking)
    {
        if (await Confirm(Texts.Get("Booking.CancelConfirm", booking.BookTitle), Texts.Get("Booking.CancelNote"), Texts.Get("Booking.Cancel"))
            && await Run(() => Api.Put($"api/bookings/{booking.ID}", booking), Texts.Get("Booking.CancelledOk")))
            await Reload();
    }

    private async Task Delete(BookingReadDto booking)
    {
        if (await Confirm(Texts.Get("Booking.DeleteConfirm", booking.BookTitle), Texts.Get("Booking.DeleteNote"), Texts.Get("Common.Delete"))
            && await Run(() => Api.Delete($"api/bookings/{booking.ID}"), Texts.Get("Booking.DeletedOk")))
            await Reload();
    }
}
