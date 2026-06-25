using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Dịch vụ quản lý phòng khám bao gồm tạo, cập nhật, xóa mềm và tìm kiếm gần vị trí.
/// </summary>
public class ClinicService : IClinicService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ClinicService> _logger;

    /// <summary>
    /// Khởi tạo ClinicService.
    /// </summary>
    /// <param name="unitOfWork">Unit of Work.</param>
    /// <param name="logger">Logger.</param>
    public ClinicService(IUnitOfWork unitOfWork, ILogger<ClinicService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ClinicViewModel>> GetAllClinicsAsync()
    {
        var clinics = await _unitOfWork.Repository<Clinic>()
            .Query()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return clinics.Select(MapToViewModel);
    }

    /// <inheritdoc />
    public async Task<ClinicViewModel?> GetByIdAsync(int id)
    {
        var clinic = await _unitOfWork.Repository<Clinic>()
            .Query()
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

        return clinic == null ? null : MapToViewModel(clinic);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ClinicViewModel>> GetNearbyAsync(
        decimal latitude,
        decimal longitude,
        double radiusKm = 10)
    {
        // Load all active clinics that have coordinates, then apply Haversine in memory.
        // For large datasets, consider a spatial index (SQL Server geography type).
        var clinics = await _unitOfWork.Repository<Clinic>()
            .Query()
            .Where(c => c.IsActive && c.Latitude != null && c.Longitude != null)
            .ToListAsync();

        var lat = (double)latitude;
        var lng = (double)longitude;

        var nearby = clinics
            .Where(c => HaversineDistanceKm(lat, lng, (double)c.Latitude!, (double)c.Longitude!) <= radiusKm)
            .OrderBy(c => HaversineDistanceKm(lat, lng, (double)c.Latitude!, (double)c.Longitude!))
            .Select(MapToViewModel);

        return nearby;
    }

    /// <inheritdoc />
    public async Task<ClinicViewModel> CreateClinicAsync(CreateClinicDto dto)
    {
        var clinic = new Clinic
        {
            Name = dto.Name,
            Address = dto.Address,
            District = dto.District,
            City = dto.City,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            ImageUrl = dto.ImageUrl,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _unitOfWork.Repository<Clinic>().AddAsync(clinic);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Phòng khám mới đã được tạo: {ClinicId} - {ClinicName}", created.Id, created.Name);

        return MapToViewModel(created);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateClinicAsync(int id, UpdateClinicDto dto)
    {
        var clinic = await _unitOfWork.Repository<Clinic>()
            .Query()
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

        if (clinic == null)
        {
            _logger.LogWarning("Không tìm thấy phòng khám với ID {ClinicId} để cập nhật.", id);
            return false;
        }

        // Partial update: only overwrite non-null fields
        if (dto.Name != null) clinic.Name = dto.Name;
        if (dto.Address != null) clinic.Address = dto.Address;
        if (dto.District != null) clinic.District = dto.District;
        if (dto.City != null) clinic.City = dto.City;
        if (dto.PhoneNumber != null) clinic.PhoneNumber = dto.PhoneNumber;
        if (dto.Email != null) clinic.Email = dto.Email;
        if (dto.ImageUrl != null) clinic.ImageUrl = dto.ImageUrl;
        if (dto.Latitude.HasValue) clinic.Latitude = dto.Latitude.Value;
        if (dto.Longitude.HasValue) clinic.Longitude = dto.Longitude.Value;

        clinic.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<Clinic>().UpdateAsync(clinic);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Phòng khám {ClinicId} đã được cập nhật.", id);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteClinicAsync(int id)
    {
        var clinic = await _unitOfWork.Repository<Clinic>()
            .Query()
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

        if (clinic == null)
        {
            _logger.LogWarning("Không tìm thấy phòng khám với ID {ClinicId} để xóa.", id);
            return false;
        }

        // Soft delete: set IsActive = false
        clinic.IsActive = false;
        clinic.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<Clinic>().UpdateAsync(clinic);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Phòng khám {ClinicId} đã được xóa mềm.", id);
        return true;
    }

    // ─── Private Helpers ─────────────────────────────────────────────────────

    /// <summary>
    /// Tính khoảng cách giữa hai tọa độ GPS bằng công thức Haversine (đơn vị: km).
    /// </summary>
    private static double HaversineDistanceKm(
        double lat1, double lng1,
        double lat2, double lng2)
    {
        const double R = 6371.0; // Earth radius in km

        var dLat = ToRad(lat2 - lat1);
        var dLng = ToRad(lng2 - lng1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2))
              * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRad(double degrees) => degrees * (Math.PI / 180.0);

    /// <summary>
    /// Ánh xạ entity Clinic sang ClinicViewModel.
    /// </summary>
    private static ClinicViewModel MapToViewModel(Clinic clinic) => new()
    {
        Id = clinic.Id,
        Name = clinic.Name,
        Address = clinic.Address,
        District = clinic.District ?? string.Empty,
        City = clinic.City ?? string.Empty,
        PhoneNumber = clinic.PhoneNumber,
        Email = clinic.Email,
        ImageUrl = clinic.ImageUrl,
        Latitude = clinic.Latitude ?? 0m,
        Longitude = clinic.Longitude ?? 0m,
        IsActive = clinic.IsActive
    };
}
