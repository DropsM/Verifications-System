using System;
using System.Collections.Generic;

namespace EmployeeVerification.Models;

/// <summary>
/// From Flutter project ya Noma
/// </summary>
public class EmployeeVerificationStatusModel
{
    public string ReferenceNumber { get; set; } = "REF-48291";
    public string CurrentStatusTitle { get; set; } = "Pending – Identity Check";
    public string CurrentStatusDescription { get; set; } = "We are reviewing your identity documents. Typical review time: 3–5 business days.";

    public List<VerificationStep> Steps { get; set; } = new()
    {
        new VerificationStep { Number = "1", Label = "Submitted", ColorClass = "bg-success" },
        new VerificationStep { Number = "2", Label = "Identity Check", ColorClass = "bg-warning" },
        new VerificationStep { Number = "3", Label = "Employment Validation", ColorClass = "bg-secondary" },
        new VerificationStep { Number = "4", Label = "Decision", ColorClass = "bg-secondary" }
    };

    public List<VerificationActivity> RecentActivities { get; set; } = new()
    {
        new VerificationActivity { Title = "Identity documents received", DateTime = DateTime.Parse("2025-08-12T10:22:00") },
        new VerificationActivity { Title = "Application submitted", DateTime = DateTime.Parse("2025-08-10T09:00:00") }
    };
}

public class VerificationStep
{
    public string Number { get; set; }
    public string Label { get; set; }
    public string ColorClass { get; set; }
}

public class VerificationActivity
{
    public string Title { get; set; }
    public DateTime DateTime { get; set; }
}
