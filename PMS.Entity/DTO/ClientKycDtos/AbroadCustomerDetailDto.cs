using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class AbroadCustomerDetailDto : IValidatableObject
    {
        public int AbroadCustomerDetailId { get; set; }
        public bool IsOutsideNepal { get; set; }
        [MaxLength(100)]
        public string IdentificationNo { get; set; }
        [MaxLength(100)]
        public string ResidenceAddress { get; set; }
        [MaxLength(100)]
        public string CloseRelativeName { get; set; }
        [MaxLength(100)]
        public string CloseRelativeAddress { get; set; }
        [MaxLength(100)]
        public string CloseRelativeIdentityNo { get; set; }
        [MaxLength(100)]
        public string CloseRelativeContactNo { get; set; }
        [MaxLength(100)]
        public string VideoVerificationName { get; set; }
        public int RelationshipId { get; set; }
        public RelationshipDto Relationship { get; set; }
        [Required]
        public int CustomerId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (IsOutsideNepal)
            {
                if (string.IsNullOrEmpty(IdentificationNo))
                    yield return new ValidationResult($"{nameof(IdentificationNo)} is required.", new[] { nameof(IdentificationNo) });

                if (string.IsNullOrEmpty(ResidenceAddress))
                    yield return new ValidationResult($"{nameof(ResidenceAddress)} is required.", new[] { nameof(ResidenceAddress) });

                if (string.IsNullOrEmpty(CloseRelativeName))
                    yield return new ValidationResult($"{nameof(CloseRelativeName)} is required.", new[] { nameof(CloseRelativeName) });

                if (string.IsNullOrEmpty(CloseRelativeAddress))
                    yield return new ValidationResult($"{nameof(CloseRelativeAddress)} is required.", new[] { nameof(CloseRelativeAddress) });

                if (string.IsNullOrEmpty(IdentificationNo))
                    yield return new ValidationResult($"{nameof(CloseRelativeIdentityNo)} is required.", new[] { nameof(CloseRelativeIdentityNo) });

                if (string.IsNullOrEmpty(IdentificationNo))
                    yield return new ValidationResult($"{nameof(CloseRelativeContactNo)} is required.", new[] { nameof(CloseRelativeContactNo) });

                if (string.IsNullOrEmpty(IdentificationNo))
                    yield return new ValidationResult($"{nameof(VideoVerificationName)} is required.", new[] { nameof(VideoVerificationName) });

                if (RelationshipId <= 0)
                    yield return new ValidationResult($"{nameof(RelationshipId)} is required.", new[] { nameof(RelationshipId) });
            }
        }
    }
}
