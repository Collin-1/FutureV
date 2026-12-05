using FutureV.Core.Entities;

namespace FutureV.Core.Interfaces;

public interface ICarRepository
{
    Task<List<Car>> GetAllAsync();
    Task<Car?> GetByIdAsync(int id);
    Task<CarImage?> GetImageAsync(int id);
    Task<List<Car>> GetSimilarAsync(Car car);
    Task AddAsync(Car car);
    Task UpdateAsync(Car car);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
