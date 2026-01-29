using CarRentalSystem.Models.DTOs;
using CarRentalSystem.Models.Models;
using Mapster;

namespace CarRentalSystem.Host;

public static class MapsterConfig
{
    public static void Register()
    {
        TypeAdapterConfig<Car, CarResponse>.NewConfig();

        TypeAdapterConfig<AddCarRequest, Car>
            .NewConfig()
            .Map(dest => dest.IsAvailable, src => true);
    }
}
