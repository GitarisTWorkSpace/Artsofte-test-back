using System.ComponentModel.DataAnnotations;

namespace Domain.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class PhoneAttribute : ValidationAttribute
{
    public PhoneAttribute()
    {
        ErrorMessage = "Номер телефона должен состоять из 11 цифр и начинаться с 7.";
    }

    public override bool IsValid(object? value)
    {
        if (value is not string phone)
        {
            return false;
        }

        return phone.Length == 11 && phone[0] == '7' && phone.All(char.IsDigit);
    }
}
