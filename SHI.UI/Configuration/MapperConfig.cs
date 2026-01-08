using AutoMapper;
using SHI.UI.Data;
using SHI.UI.Services.Base;

namespace SHI.UI.Configuration
{
    public class MapperConfig: Profile
    {
        public MapperConfig() 
        {
            CreateMap<TeamCreateDto, Team>().ReverseMap();
            CreateMap<TeamUpdateDto, Team>().ReverseMap();
            CreateMap<LkuHealthTopic, LkuHealthTopicRead>().ReverseMap();
            CreateMap<SHIHistoryItem, SHIHistoryViewModel>().ReverseMap();
            CreateMap<SHIHistoryViewModel, SHIHistoryItem>().ReverseMap();

        }
    }
}
