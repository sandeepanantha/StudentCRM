using StudentCrm.Domain.Entities;
using StudentCrm.Domain.Exceptions;

namespace StudentCrm.Domain.Tests;

[TestClass]
public class BookingAndCapacityTests
{
    [TestMethod]
    public void IncrementEnrolledCount_ThrowsWhenAtMaxCapacity()
    {
        var section = new ClassSection("A", null, 1, 1, null, DateOnly.FromDateTime(DateTime.UtcNow),
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)));
        section.MaxCapacity = 1;
        section.IncrementEnrolledCount();
        Assert.Throws<CapacityExceededException>(() => section.IncrementEnrolledCount());
    }

    [TestMethod]
    public void Booking_OverlapsUsesHalfOpenInterval()
    {
        var start = DateTimeOffset.UtcNow;
        var booking = new Booking(1, null, start, start.AddHours(1));
        Assert.IsTrue(booking.Overlaps(start.AddMinutes(30), start.AddHours(2)));
        Assert.IsFalse(booking.Overlaps(start.AddHours(1), start.AddHours(2))); // touches end: no overlap
        Assert.Throws<ArgumentException>(() => new Booking(1, null, start, start));
    }
}
