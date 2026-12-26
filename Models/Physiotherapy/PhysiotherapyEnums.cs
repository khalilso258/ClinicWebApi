namespace Clinic.Models.Physiotherapy;

public enum MedicalRecordStatus : byte
{
    Active = 1,
    Resolved = 2,
    Inactive = 3,
}

public enum EpisodeStatus : byte
{
    Active = 1,
    OnHold = 2,
    Completed = 3,
    Cancelled = 4,
}

public enum PrecautionSeverity : byte
{
    Low = 1,
    Moderate = 2,
    High = 3,
    Critical = 4,
}

public enum AssessmentType : byte
{
    Initial = 1,
    FollowUp = 2,
    Final = 3,
}

public enum BodySide : byte
{
    Right = 1,
    Left = 2,
}

public enum TreatmentPlanStatus : byte
{
    Draft = 1,
    Active = 2,
    Completed = 3,
    Cancelled = 4,
    Superseded = 5,
}

public enum GoalStatus : byte
{
    NotStarted = 1,
    InProgress = 2,
    Achieved = 3,
    NotAchieved = 4,
}

public enum SessionStatus : byte
{
    Scheduled = 1,
    Completed = 2,
    Cancelled = 3,
    NoShow = 4,
}

public enum PrescriptionStatus : byte
{
    Active = 1,
    Paused = 2,
    Completed = 3,
    Cancelled = 4,
}
