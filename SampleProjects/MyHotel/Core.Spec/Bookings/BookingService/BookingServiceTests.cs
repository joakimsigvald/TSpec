using Moq;

namespace MyHotel.Core.Spec.Bookings.BookingService;

public class BookingServiceTests
{
    private const int Nights = 2;
    private const int BookingNumber = 42;

    private static readonly DateOnly Arrival = LaterDay;
    private static readonly DateOnly Departure = Arrival.AddDays(Nights);
    private readonly Room _room = new("101", 2, "Double", 1200);

    private readonly BookingRequest _request =
        new(new BookingInfo("101", "Ada Lovelace", 2), new BookingPeriod(Arrival, Departure));

    private readonly Mock<IRoomStore> _roomStore = new();
    private readonly Mock<IBookingStore> _bookingStore = new();
    private readonly Mock<IBookingNumberGenerator> _bookingNumbers = new();
    private readonly Core.Bookings.BookingService _service;

    public BookingServiceTests()
    {
        _roomStore.Setup(store => store.Load()).ReturnsAsync([_room]);
        _bookingStore.Setup(store => store.Load()).ReturnsAsync([]);
        _bookingNumbers.Setup(generator => generator.Next()).ReturnsAsync(BookingNumber);
        _service = new(_bookingStore.Object, _roomStore.Object, _bookingNumbers.Object, TodayIs(Today));
    }

    [Fact]
    public async Task Book_RoomExistsWithNoBookings_ReturnsTheBookingWithTheNumberItWasGiven()
    {
        var booking = await _service.Book(_request);

        var expected = new Booking(
            BookingNumber,
            _request.Info,
            _request.Period,
            new BookingState(BookingStatus.Open, [BookingAction.Cancel, BookingAction.Pay]),
            new BookingPayment(Nights * _room.PricePerNight, false));
        Assert.Equal(expected, booking);
    }

    [Fact]
    public async Task Book_RoomExistsWithNoBookings_StoresItAtThePricePerNightOfItsRoom()
    {
        await _service.Book(_request);

        var expected = new StoredBooking(
            BookingNumber,
            _request.Info,
            _request.Period,
            _room.PricePerNight,
            BookingStage.Booked,
            false);
        _bookingStore.Verify(store => store.Save(
            It.Is<IReadOnlyList<StoredBooking>>(saved => saved.SequenceEqual(new[] { expected }))));
    }
}
