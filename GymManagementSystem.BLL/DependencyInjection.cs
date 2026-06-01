using GymManagementSystem.BLL.Mapping;
using GymManagementSystem.BLL.Services;
using GymManagementSystem.DAL;
using Microsoft.Extensions.DependencyInjection;

namespace GymManagementSystem.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDataAccessLayer(connectionString);
        services.AddAutoMapper(_ => { }, typeof(GymProfile));
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ISelectListService, SelectListService>();
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<ITrainerService, TrainerService>();
        services.AddScoped<IPlanService, PlanService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IMembershipService, MembershipService>();
        services.AddScoped<IBookingService, BookingService>();

        return services;
    }
}
