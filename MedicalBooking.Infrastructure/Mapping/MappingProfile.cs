using AutoMapper;
using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.Entities;
using MedicalBooking.Core.ViewModels;
using MedicalBooking.Core.Enums;
using MedicalBooking.Common.Helpers;

namespace MedicalBooking.Infrastructure.Mapping;

/// <summary>
/// AutoMapper profile for mapping between entities, ViewModels, and DTOs.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ============================================================
        // DoctorProfile mappings
        // ============================================================
        CreateMap<DoctorProfile, DoctorListViewModel>()

            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
            .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.User != null ? src.User.AvatarUrl : null))
            .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src =>
                src.DoctorClinics != null && src.DoctorClinics.Any(dc => dc.IsActive)
                    ? src.DoctorClinics.First(dc => dc.IsActive).Clinic.Name
                    : string.Empty))
            .ForMember(dest => dest.ClinicAddress, opt => opt.MapFrom(src =>
                src.DoctorClinics != null && src.DoctorClinics.Any(dc => dc.IsActive)
                    ? src.DoctorClinics.First(dc => dc.IsActive).Clinic.Address
                    : string.Empty))
            .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src =>
                src.Reviews != null && src.Reviews.Any(r => r.Status == ReviewStatus.Approved)
                    ? src.Reviews.Where(r => r.Status == ReviewStatus.Approved).Average(r => r.Rating)
                    : 0))
            .ForMember(dest => dest.TotalReviews, opt => opt.MapFrom(src =>
                src.Reviews != null ? src.Reviews.Count(r => r.Status == ReviewStatus.Approved) : 0));

        CreateMap<DoctorProfile, DoctorProfileViewModel>()
            .IncludeBase<DoctorProfile, DoctorListViewModel>()
            .ForMember(dest => dest.Schedules, opt => opt.MapFrom(src => src.DoctorSchedules))
            .ForMember(dest => dest.RecentReviews, opt => opt.MapFrom(src =>
                src.Reviews != null
                    ? src.Reviews.Where(r => r.Status == ReviewStatus.Approved)
                                 .OrderByDescending(r => r.CreatedAt)
                                 .Take(10)
                    : Enumerable.Empty<Review>()))
            .ForMember(dest => dest.Clinics, opt => opt.MapFrom(src =>
                src.DoctorClinics != null
                    ? src.DoctorClinics.Where(dc => dc.IsActive).Select(dc => dc.Clinic)
                    : Enumerable.Empty<Clinic>()));

        // ============================================================
        // DoctorSchedule mappings
        // ============================================================
        CreateMap<DoctorSchedule, DoctorScheduleViewModel>()
            .ForMember(dest => dest.TimeSlots, opt => opt.MapFrom(src => src.TimeSlots));

        // ============================================================
        // TimeSlot mappings
        // ============================================================
        CreateMap<TimeSlot, TimeSlotViewModel>();

        // ============================================================
        // Clinic mappings
        // ============================================================
        CreateMap<Clinic, ClinicViewModel>();
        CreateMap<CreateClinicDto, Clinic>();
        CreateMap<UpdateClinicDto, Clinic>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // ============================================================
        // Appointment mappings
        // ============================================================
        CreateMap<Appointment, AppointmentListViewModel>()
            .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient != null ? src.Patient.FullName : string.Empty))
            .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor != null && src.Doctor.User != null ? src.Doctor.User.FullName : string.Empty))
            .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Doctor != null ? src.Doctor.Specialization : string.Empty))
            .ForMember(dest => dest.AppointmentDate, opt => opt.MapFrom(src => src.TimeSlot != null ? src.TimeSlot.SlotDateTime.Date : DateTime.MinValue))
            .ForMember(dest => dest.AppointmentTime, opt => opt.MapFrom(src => src.TimeSlot != null ? src.TimeSlot.SlotDateTime.TimeOfDay : TimeSpan.Zero))
            .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic != null ? src.Clinic.Name : string.Empty));

        CreateMap<Appointment, AppointmentDetailViewModel>()
            .IncludeBase<Appointment, AppointmentListViewModel>()
            .ForMember(dest => dest.ClinicAddress, opt => opt.MapFrom(src => src.Clinic != null ? src.Clinic.Address : string.Empty))
            .ForMember(dest => dest.DoctorAvatarUrl, opt => opt.MapFrom(src => src.Doctor != null && src.Doctor.User != null ? src.Doctor.User.AvatarUrl : null))
            .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(src => src.Payment != null ? src.Payment.Status : (PaymentStatus?)null))
            .ForMember(dest => dest.PaymentTransactionId, opt => opt.MapFrom(src => src.Payment != null ? src.Payment.TransactionId : null))
            .ForMember(dest => dest.MedicalRecords, opt => opt.MapFrom(src => src.MedicalRecords))
            .ForMember(dest => dest.Prescriptions, opt => opt.MapFrom(src => src.Prescriptions));

        CreateMap<CreateAppointmentDto, Appointment>();

        // ============================================================
        // Review mappings
        // ============================================================
        CreateMap<Review, ReviewViewModel>()
            .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient != null ? src.Patient.FullName : string.Empty))
            .ForMember(dest => dest.PatientAvatarUrl, opt => opt.MapFrom(src => src.Patient != null ? src.Patient.AvatarUrl : null))
            .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor != null && src.Doctor.User != null ? src.Doctor.User.FullName : string.Empty));

        CreateMap<CreateReviewDto, Review>();

        // ============================================================
        // MedicalRecord mappings
        // ============================================================
        CreateMap<MedicalRecord, MedicalRecordViewModel>();
        CreateMap<CreateMedicalRecordDto, MedicalRecord>();

        // ============================================================
        // Prescription mappings
        // ============================================================
        CreateMap<Prescription, PrescriptionViewModel>();

        // ============================================================
        // Notification mappings
        // ============================================================
        CreateMap<Notification, NotificationViewModel>()
            .ForMember(dest => dest.TimeAgo, opt => opt.MapFrom(src => DateTimeHelper.GetTimeAgo(src.CreatedAt)));

        // ============================================================
        // DiscountCode mappings
        // ============================================================
        CreateMap<DiscountCode, DiscountCodeViewModel>();
        CreateMap<CreateDiscountCodeDto, DiscountCode>();

        // ============================================================
        // Payment mappings
        // ============================================================
        CreateMap<Payment, PaymentViewModel>();

        // ============================================================
        // DoctorSchedule DTO -> Entity
        // ============================================================
        CreateMap<CreateDoctorScheduleDto, DoctorSchedule>()
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));
    }
}

/// <summary>
/// Simple payment view model for API responses.
/// </summary>
public class PaymentViewModel
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public string? TransactionId { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? InvoiceUrl { get; set; }
}
