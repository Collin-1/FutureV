using FutureV.Core.Entities;

namespace FutureV.ViewModels;

public record VehicleDetailsViewModel(Car Vehicle, IReadOnlyList<Car> SimilarVehicles);
