using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nov2026.ConsoleApp;

internal class StudentDto
{
    public int StudentId { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public string Gender { get; set; } = string.Empty;

    public string MobileNo { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string FatherName { get; set; } = string.Empty;

    public DateTime CreatedDateTime { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime? ModifiedDateTime { get; set; } // nullable

    public string? ModifiedBy { get; set; }

    public bool DeleteFlag { get; set; }
}
