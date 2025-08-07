using AutoMapper;
using TaskManagament.Dto;
using TaskManagament.Models;
using TaskManagament.Helper;

namespace TaskManagament.Helper
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            CreateMap<Project, ProjectDto>();
            CreateMap<ProjectDto, Project>();
            CreateMap<RoleDto, Role>();
            CreateMap<Role, RoleDto>();
            CreateMap<Permission, PermissionDto>();
            CreateMap<PermissionDto, Permission>();
            CreateMap<RolePermissionList, RolePermissionListDto>();
            CreateMap<RolePermissionListDto, RolePermissionList>();
            CreateMap<User, UserDto>();
            CreateMap<UserDto, User>();
            CreateMap<TaskManagament.Models.Task, TaskDto>();
            CreateMap<TaskDto, TaskManagament.Models.Task>();
            CreateMap<TaskWorkLog, TaskWorkLogDto>();
            CreateMap<TaskWorkLogDto, TaskWorkLog>();
            CreateMap<TaskWorkLog, TaskWorkLogDto>()
    .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Task.Project.Name));

            CreateMap<TaskWorkLogDto, TaskWorkLog>();

        }
    }
}
