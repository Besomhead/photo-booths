using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;

namespace PhotoBooths.Interfaces
{
    public interface IBookingRepository : IDisposable
    {

        public List<BookingDto> GetAllForBooth(int boothId);
        public List<BookingDto> GetAllForUser(int userId);

        public Task<BookingDto> Create(CreateBookingRequest request);
        public Task<BookingDto> Delete(int bookingId);

        public Task<BookingDto> UpdateStatus(UpdateBookingStatusRequest request);

        public Task<int> Save();
    }
}
