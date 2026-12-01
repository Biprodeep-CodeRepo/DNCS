using DNCS.Application.Features.Notes.Create;
using DNCS.Application.Features.Notes.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace DNCS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Application layer service registrations go here
        services.AddScoped<CreateNoteHandler>();
        services.AddScoped<GetMyNotesQueryHandler>();
        services.AddScoped<GetNoteDetailsQueryHandler>();
        return services;
    }
}
