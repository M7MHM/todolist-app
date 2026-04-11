using AutoMapper;
using ToDoList.Dtos;
using ToDoList.Model;

namespace ToDoList.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap< Tasks,TasksDto>().ReverseMap();
            CreateMap<Users , UsersDto>().ReverseMap();
        }
    }
}
