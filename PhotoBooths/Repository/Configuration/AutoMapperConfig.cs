using AutoMapper;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Enum;
using PhotoBooths.Models;

namespace PhotoBooths.Repository.Configuration
{
    public class AutoMapperConfig
    {
        private static readonly Mapper MAPPER = InitMapper();

        private static Mapper InitMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Booking, BookingDto>();

                cfg.CreateMap<BoothReview, BoothReviewDto>();

                cfg.CreateMap<Location, LocationDto>()
                    .ForMember(dest => dest.BoothCount, opt => opt.MapFrom(src => src.Booths != null ? src.Booths.Count : 0));

                cfg.CreateMap<PhotoBooth, PhotoBoothDto>();

                cfg.CreateMap<User, UserDto>()
                    .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.Roles.Select(r => r.ToString()).ToList()));

                cfg.CreateMap<UserDto, User>()
                    .ForMember(u => u.Roles, opt => opt.MapFrom(src => src.Roles.Select(r => System.Enum.Parse<RoleName>(r))))
                    .ForMember(u => u.Reviews, opt => opt.Ignore())
                    .ForMember(u => u.Bookings, opt => opt.Ignore())
                    .ForMember(u => u.CreatedAt, opt => opt.Ignore())
                    .ForMember(u => u.UpdatedAt, opt => opt.Ignore())
                    .ForMember(u => u.IsActive, opt => opt.Ignore());

                cfg.CreateMap<CreateBookingRequest, Booking>()
                    .ForMember(b => b.BookingId, opt => opt.Ignore())
                    .ForMember(b => b.User, opt => opt.Ignore())
                    .ForMember(b => b.Booth, opt => opt.Ignore())
                    .ForMember(b => b.Status, opt => opt.MapFrom(src => BookingStatus.PENDING));

                cfg.CreateMap<CreateBoothReviewRequest, BoothReview>()
                    .ForMember(r => r.ReviewId, opt => opt.Ignore())
                    .ForMember(r => r.ReviewDate, opt => opt.MapFrom(src => DateTime.Now))
                    .ForMember(r => r.User, opt => opt.Ignore())
                    .ForMember(r => r.Booth, opt => opt.Ignore());

                cfg.CreateMap<CreateLocationRequest, Location>()
                    .ForMember(l => l.LocationId, opt => opt.Ignore())
                    .ForMember(l => l.Booths, opt => opt.Ignore());

                cfg.CreateMap<CreatePhotoBoothRequest, PhotoBooth>()
                    .ForMember(p => p.Location, opt => opt.Ignore())
                    .ForMember(p => p.BoothId, opt => opt.Ignore())
                    .ForMember(p => p.Reviews, opt => opt.Ignore())
                    .ForMember(p => p.Bookings, opt => opt.Ignore());
            });

            config.AssertConfigurationIsValid();

            return new Mapper(config);
        }

        public Mapper GetMapper()
        {
            return MAPPER;
        }
    }
}
