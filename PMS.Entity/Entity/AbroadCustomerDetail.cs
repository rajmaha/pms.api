using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Entity.Entity
{

    [Table("AbroadCustomerDetail")]
    public class AbroadCustomerDetail
    {
        public int AbroadCustomerDetailId { get; set; }

        [Required]
        [MaxLength(100)]
        public string IdentificationNo { get; set; }
        [Required]
        [MaxLength(100)]
        public string ResidenceAddress { get; set; }
        [Required]
        [MaxLength(100)]
        public string CloseRelativeName { get; set; }
        [Required]
        [MaxLength(100)]
        public string CloseRelativeAddress { get; set; }
        [Required]
        [MaxLength(100)]
        public string CloseRelativeIdentityNo { get; set; }
        [Required]
        [MaxLength(100)]
        public string CloseRelativeContactNo { get; set; }
        [Required]
        [MaxLength(100)]
        public string VideoVerificationName { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }

        public int RelationshipId { get; set; }
        public Relationship Relationship { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

    }
}