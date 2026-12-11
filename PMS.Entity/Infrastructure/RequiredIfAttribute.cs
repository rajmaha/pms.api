using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Infrastructure
{
    public class RequiredIfAttribute : ValidationAttribute
    {
        private string _DependentPropertyName;
        private string _RequiredValue;
        public RequiredIfAttribute(string dependentPropertyName, string requiredValue)
        {
            _DependentPropertyName = dependentPropertyName;
            _RequiredValue = requiredValue;
        }

        //public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        //{
        //    ModelClientValidationRule rule = new ModelClientValidationRule();
        //    rule.ValidationType = "requiredif";
        //    rule.ErrorMessage = metadata.DisplayName + " is required.";
        //    rule.ValidationParameters.Add("dependentproperty", _DependentPropertyName);
        //    rule.ValidationParameters.Add("requiredvalue", _RequiredValue);

        //    yield return rule;
        //}

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {

            string dependentPropertyValue = string.Empty;
            if (validationContext.ObjectInstance.GetType().GetProperty(_DependentPropertyName) != null)
                dependentPropertyValue = (validationContext.ObjectInstance.GetType().GetProperty(_DependentPropertyName).GetValue(validationContext.ObjectInstance) ?? "").ToString();

            if (dependentPropertyValue.Trim() == _RequiredValue && (value == null || (value != null && string.IsNullOrEmpty(value.ToString()))))
                return new ValidationResult(validationContext.DisplayName + " is required.");
            else
                return ValidationResult.Success;

        }
    }
}
