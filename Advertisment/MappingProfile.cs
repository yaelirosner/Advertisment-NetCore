using Advertisment.Core.DTOs;
using Advertisment.Core.Entities;
using Advertisment.Models;
using AutoMapper;

namespace Advertisment
{
    public class MappingProfile:Profile
    {
            public MappingProfile()
            {
            // בתוך MappingProfile:
            CreateMap<AdverPostPutModel, Adver>()
                .ForMember(dest => dest.id, opt => opt.Ignore())
                .ForMember(dest => dest.Advertiser, opt => opt.Ignore()); // מתעלמים מהאובייקט המורכב
                                                                          // אין צורך להוסיף את ה-AdvertiserId כאן אם הוא לא קיים ב-DTO, 
                                                                          // אבל אם תרצה להעביר אותו ב-DTO בעתיד, תוסיף אותו שם.
            CreateMap<Adver, AdverPostPutModel>();

                CreateMap<AdvertiserPostPutModel, Advertiser>()
                    .ForMember(dest => dest.id, opt => opt.Ignore());
                CreateMap<Advertiser, AdvertiserPostPutModel>();

                CreateMap<Core.Entities.Route, RoutePostPutModel>().ReverseMap();


                CreateMap<Adver, AdverDTO>().ReverseMap();
                CreateMap<Advertiser, AdvertiserDTO>().ReverseMap();
                CreateMap<Core.Entities.Route, RouteDTO>().ReverseMap();
            }
    }
}  
       