using AutoMapper;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.DAL.Models;

namespace GymManagementSystem.BLL.Mapping;

public class GymProfile : Profile
{
    public GymProfile()
    {
        CreateMap<Plan, PlanEditDto>().ReverseMap();
        CreateMap<Session, SessionFormDto>().ReverseMap();
    }
}
