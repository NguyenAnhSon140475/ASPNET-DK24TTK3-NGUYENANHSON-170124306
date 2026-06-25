namespace MedicalBooking.Common.Constants;

public static class Policies
{
    public const string AdminOnly = "AdminOnly";
    public const string DoctorOnly = "DoctorOnly";
    public const string PatientOnly = "PatientOnly";
    public const string ReceptionistOnly = "ReceptionistOnly";
    public const string DoctorOrAdmin = "DoctorOrAdmin";
    public const string DoctorOrReceptionist = "DoctorOrReceptionist";
    public const string AdminOrReceptionist = "AdminOrReceptionist";
}
