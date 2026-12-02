namespace CyberAcademy.Domain;

public enum Platform { Academy, TryHackMe, HackTheBoxAcademy, PortSwigger, MicrosoftLearn, Other }

public enum Difficulty { Beginner, Intermediate, Advanced }

public enum StepKind { External, Lesson, Quiz, Challenge, Lab, Exam }

public enum ProgressStatus { NotStarted, InProgress, Completed }

public enum ProgressSource { Manual, Validated }

/// <summary>How progress on an external resource can be tracked.</summary>
public enum SyncMode { OfficialApi, DeepLink, Manual, CertificateRegistration }
