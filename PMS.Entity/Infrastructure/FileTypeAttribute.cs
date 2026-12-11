using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;

namespace PMS.Entity.Infrastructure
{
    public class FileTypeAttribute: ValidationAttribute
    {
        private string _RequiredValue;
        public FileTypeAttribute(string requiredValue)
        {
            _RequiredValue = requiredValue;
        }

        //public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        //{
        //    ModelClientValidationRule rule = new ModelClientValidationRule();
        //    rule.ValidationType = "filetype";
        //    rule.ErrorMessage = string.Format("File type must be one of the following: {0}", _RequiredValue);
        //    rule.ValidationParameters.Add("validextensions", _RequiredValue);

        //    yield return rule;
        //}

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            IFormFile file = value as IFormFile;
            var validExtensions = _RequiredValue.Split(',').ToList();
            string fileExtension = string.Empty;
            if(file != null)
            {
                fileExtension = Path.GetExtension(file.FileName).Trim('.');
            }

            if (file is null || validExtensions.Contains(fileExtension.ToLower()))
            {
                return ValidationResult.Success;
            }
            else
                return new ValidationResult(string.Format("File type must be one of the following: {0}", _RequiredValue));

        }
    }
}