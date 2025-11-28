using System;
using System.ComponentModel.DataAnnotations;

public class Student
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Course { get; set; } = "";

    public string Phone { get; set; } = "";

    public string City { get; set; } = "";

    [Display(Name = "Fee Paid")]
    [Range(0, double.MaxValue)]
    public double FeePaid { get; set; }

    [Display(Name = "Admission Date")]
    public DateTime AdmissionDate { get; set; } = DateTime.Today;
}
