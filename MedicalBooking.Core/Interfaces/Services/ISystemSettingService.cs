using MedicalBooking.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Interface for System Setting service operations.
/// </summary>
public interface ISystemSettingService
{
    Task<SystemSetting?> GetByIdAsync(int id);
    Task<SystemSetting?> GetByKeyAsync(string key);
    Task<IEnumerable<SystemSetting>> GetAllAsync();
    Task<SystemSetting> CreateAsync(SystemSetting setting);
    Task UpdateAsync(SystemSetting setting);
    Task DeleteAsync(int id);
}
