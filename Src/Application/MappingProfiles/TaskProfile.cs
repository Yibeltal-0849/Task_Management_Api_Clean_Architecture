using AutoMapper;
using Task_Management.Application.DTOs.Task;
using EntityTasks = Task_Management.Domain.Entities.Tasks;


namespace Task_Management.Application.MappingProfiles
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            CreateMap<EntityTasks, TaskDto>().ReverseMap();

            CreateMap<CreateTaskDto, EntityTasks>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<UpdateTaskDto, EntityTasks>();
        }
    }
}
