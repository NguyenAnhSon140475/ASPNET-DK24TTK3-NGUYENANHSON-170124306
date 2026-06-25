using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalBooking.Infrastructure.Services;

public class SystemSettingService : ISystemSettingService
{
    private readonly IUnitOfWork _unitOfWork;

    public SystemSettingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SystemSetting?> GetByIdAsync(int id)
    {
        return await _unitOfWork.Repository<SystemSetting>()
            .Query()
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<SystemSetting?> GetByKeyAsync(string key)
    {
        return await _unitOfWork.Repository<SystemSetting>()
            .Query()
            .FirstOrDefaultAsync(s => s.Key == key);
    }

    public async Task<IEnumerable<SystemSetting>> GetAllAsync()
    {
        return await _unitOfWork.Repository<SystemSetting>()
            .Query()
            .ToListAsync();
    }

    public async Task<SystemSetting> CreateAsync(SystemSetting setting)
    {
        var created = await _unitOfWork.Repository<SystemSetting>().AddAsync(setting);
        await _unitOfWork.SaveChangesAsync();
        return created;
    }

    public async Task UpdateAsync(SystemSetting setting)
    {
        await _unitOfWork.Repository<SystemSetting>().UpdateAsync(setting);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var setting = await GetByIdAsync(id);
        if (setting != null)
        {
            await _unitOfWork.Repository<SystemSetting>().DeleteAsync(setting);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
