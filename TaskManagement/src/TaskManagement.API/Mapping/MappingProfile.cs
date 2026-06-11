using AutoMapper;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;

namespace TaskManagement.API.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User
        CreateMap<User, UserDto>();
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();

        // Project
        CreateMap<Project, ProjectDto>()
            .ForMember(d => d.TaskCount, o => o.MapFrom(s => s.Tasks.Count));
        CreateMap<CreateProjectDto, Project>();
        CreateMap<UpdateProjectDto, Project>();

        // TaskItem
        CreateMap<TaskItem, TaskItemDto>()
            .ForMember(d => d.ProjectName,      o => o.MapFrom(s => s.Project != null ? s.Project.Name : null))
            .ForMember(d => d.AssignedUserName, o => o.MapFrom(s => s.AssignedUser != null
                ? $"{s.AssignedUser.FirstName} {s.AssignedUser.LastName}"
                : null))
            .ForMember(d => d.CommentCount, o => o.MapFrom(s => s.Comments.Count));
        CreateMap<CreateTaskItemDto, TaskItem>();
        CreateMap<UpdateTaskItemDto, TaskItem>();

        // Comment
        CreateMap<Comment, CommentDto>()
            .ForMember(d => d.TaskTitle, o => o.MapFrom(s => s.Task != null ? s.Task.Title : null));
        CreateMap<CreateCommentDto, Comment>();
        CreateMap<UpdateCommentDto, Comment>();
    }
}
