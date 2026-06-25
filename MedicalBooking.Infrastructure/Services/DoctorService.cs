using AutoMapper;
using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Enums;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Service for managing doctor profiles, search, and verification workflow.
/// </summary>
public class DoctorService : IDoctorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<DoctorService> _logger;

    public DoctorService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<DoctorService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<DoctorProfileViewModel?> GetDoctorProfileAsync(int id)
    {
        var doctor = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .Include(d => d.User)
            .Include(d => d.DoctorClinics).ThenInclude(dc => dc.Clinic)
            .Include(d => d.DoctorSchedules).ThenInclude(s => s.TimeSlots)
            .Include(d => d.Reviews).ThenInclude(r => r.Patient)
            .FirstOrDefaultAsync(d => d.Id == id);

        return doctor == null ? null : _mapper.Map<DoctorProfileViewModel>(doctor);
    }

    public async Task<DoctorProfileViewModel?> GetDoctorProfileByUserIdAsync(string userId)
    {
        var doctor = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .Include(d => d.User)
            .Include(d => d.DoctorClinics).ThenInclude(dc => dc.Clinic)
            .Include(d => d.DoctorSchedules).ThenInclude(s => s.TimeSlots)
            .Include(d => d.Reviews).ThenInclude(r => r.Patient)
            .FirstOrDefaultAsync(d => d.UserId == userId);

        return doctor == null ? null : _mapper.Map<DoctorProfileViewModel>(doctor);
    }

    public async Task<IEnumerable<DoctorListViewModel>> SearchDoctorsAsync(
        string? keyword, string? specialization, string? city, decimal? maxFee, int page, int pageSize)
    {
        var query = _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .Include(d => d.User)
            .Include(d => d.DoctorClinics).ThenInclude(dc => dc.Clinic)
            .Include(d => d.Reviews)
            .Where(d => d.IsVerified);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(d => 
                (d.User != null && d.User.FullName != null && d.User.FullName.Contains(keyword)) || 
                d.Specialization.Contains(keyword) ||
                (d.Biography != null && d.Biography.Contains(keyword)) ||
                (d.TreatedDiseases != null && d.TreatedDiseases.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(specialization))
            query = query.Where(d => d.Specialization.Contains(specialization));

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(d => d.DoctorClinics.Any(dc =>
                dc.IsActive && dc.Clinic.City.Contains(city)));

        if (maxFee.HasValue)
            query = query.Where(d => d.ConsultationFee <= maxFee.Value);

        var doctors = await query
            .OrderByDescending(d => d.Reviews.Count(r => r.Status == ReviewStatus.Approved))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return _mapper.Map<IEnumerable<DoctorListViewModel>>(doctors);
    }

    public async Task<IEnumerable<DoctorListViewModel>> GetFeaturedDoctorsAsync(int count = 6)
    {
        var doctors = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .Include(d => d.User)
            .Include(d => d.DoctorClinics).ThenInclude(dc => dc.Clinic)
            .Include(d => d.Reviews)
            .Where(d => d.IsVerified)
            .OrderByDescending(d => d.Reviews.Where(r => r.Status == ReviewStatus.Approved).Average(r => (double?)r.Rating) ?? 0)
            .ThenByDescending(d => d.YearsOfExperience)
            .Take(count)
            .ToListAsync();

        return _mapper.Map<IEnumerable<DoctorListViewModel>>(doctors);
    }

    public async Task<bool> UpdateDoctorProfileAsync(int id, UpdateDoctorProfileDto dto)
    {
        var doctor = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null) return false;

        if (!string.IsNullOrEmpty(dto.Bio)) doctor.Biography = dto.Bio;
        if (!string.IsNullOrEmpty(dto.Education)) doctor.Education = dto.Education;
        if (!string.IsNullOrEmpty(dto.Specialization)) doctor.Specialization = dto.Specialization;
        if (dto.ConsultationFee.HasValue) doctor.ConsultationFee = dto.ConsultationFee.Value;
        if (dto.ConsultationFeePerMinute.HasValue) doctor.ConsultationFeePerMinute = dto.ConsultationFeePerMinute.Value;
        if (dto.YearsOfExperience.HasValue) doctor.YearsOfExperience = dto.YearsOfExperience.Value;
        if (!string.IsNullOrEmpty(dto.CertificationUrl)) doctor.CertificateUrls = dto.CertificationUrl;

        await _unitOfWork.Repository<DoctorProfile>().UpdateAsync(doctor);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Doctor profile {DoctorId} updated", id);
        return true;
    }

    public async Task<bool> VerifyDoctorAsync(int id)
    {
        var doctor = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null) return false;

        doctor.IsVerified = true;
        await _unitOfWork.Repository<DoctorProfile>().UpdateAsync(doctor);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Doctor {DoctorId} verified by admin", id);
        return true;
    }

    public async Task<bool> RejectDoctorAsync(int id)
    {
        var doctor = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null) return false;

        doctor.IsVerified = false;
        await _unitOfWork.Repository<DoctorProfile>().UpdateAsync(doctor);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Doctor {DoctorId} rejected by admin", id);
        return true;
    }

    public async Task<IEnumerable<DoctorListViewModel>> GetPendingVerificationAsync()
    {
        var doctors = await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .Include(d => d.User)
            .Include(d => d.DoctorClinics).ThenInclude(dc => dc.Clinic)
            .Where(d => !d.IsVerified)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

        return _mapper.Map<IEnumerable<DoctorListViewModel>>(doctors);
    }

    public async Task<IEnumerable<string>> GetSpecializationsAsync()
    {
        return await _unitOfWork.Repository<DoctorProfile>()
            .Query()
            .Where(d => d.IsVerified)
            .Select(d => d.Specialization)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();
    }
}
