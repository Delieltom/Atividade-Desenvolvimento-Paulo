using System;
using System.ComponentModel.DataAnnotations;

namespace Shared.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class NotEmptyOrWhitespaceAttribute : ValidationAttribute
    {
        public NotEmptyOrWhitespaceAttribute()
        {
            ErrorMessage = "O campo não pode ser vazio ou apenas espaços em branco.";
        }

        public override bool IsValid(object value)
        {
            if (value == null) return false;
            if (value is string s)
            {
                return !string.IsNullOrWhiteSpace(s);
            }
            return true;
        }
    }
}
