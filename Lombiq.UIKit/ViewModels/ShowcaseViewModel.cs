using System.ComponentModel.DataAnnotations;

namespace Lombiq.UIKit.ViewModels;

public enum Status
{
    Approved,
    Denied,
    Pending,
}

public class ShowcaseViewModel
{
    [Required]
    public string TextBox1 { get; set; } = string.Empty;
    public string TextBox2 { get; set; } = string.Empty;
    public string TextBox3 { get; set; } = string.Empty;

    [Required]
    public string TextBox4 { get; set; } = string.Empty;
    public string TextBox5 { get; set; } = string.Empty;

    [Required]
    public string TextBox6 { get; set; } = string.Empty;
    public string TextBox7 { get; set; } = string.Empty;
    public string TextBox8 { get; set; } = string.Empty;
    public string TextBox9 { get; set; } = string.Empty;
    public string TextBox10 { get; set; } = string.Empty;
    public string TextBox11 { get; set; } = string.Empty;

    [Required]
    public string TextBox1Disabled { get; set; } = string.Empty;
    public string TextBox2Disabled { get; set; } = string.Empty;
    public string TextBox3Disabled { get; set; } = string.Empty;
    public string TextBox4Disabled { get; set; } = string.Empty;
    public string TextBox5Disabled { get; set; } = string.Empty;

    [Required]
    public bool CheckboxFalse1 { get; set; }
    public bool CheckboxFalse2 { get; set; }
    [Required]
    public bool CheckboxFalse3 { get; set; }
    [Required]
    public bool CheckboxFalse4 { get; set; }
    public bool CheckboxFalse2Disabled { get; set; }

    [Required]
    public bool CheckboxTrue1 { get; set; } = true;
    public bool CheckboxTrue2 { get; set; } = true;
    public bool CheckboxTrue2Disabled { get; set; } = true;
    public bool Dropdown { get; set; }
    public bool DropdownDisabled { get; set; }
    [Required]
    public Status Status { get; set; }
    public Status StatusDisabled { get; set; }
}
