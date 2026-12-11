using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace PMS.Entity.Infrastructure
{
    public class NotRequiredIfAttribute : ValidationAttribute
    {

        private string _DependentPropertyName;
        private string _RequiredValue;

        public NotRequiredIfAttribute(string dependentPropertyName, string requiredValue)
        {
            _DependentPropertyName = dependentPropertyName;
            _RequiredValue = requiredValue;
        }


        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string dependentPropertyValue = string.Empty;

            if (validationContext.ObjectInstance.GetType().GetProperty(_DependentPropertyName) != null)
                dependentPropertyValue = (validationContext.ObjectInstance.GetType().GetProperty(_DependentPropertyName).GetValue(validationContext.ObjectInstance) ?? string.Empty).ToString();

            var requiredValueList = (_RequiredValue ?? "").Split(',');

            if (!requiredValueList.Contains(dependentPropertyValue) && (value == null || string.IsNullOrEmpty(value.ToString())))
                return new ValidationResult(validationContext.DisplayName + " is required.");
            else
                return ValidationResult.Success;

        }
    }
}
