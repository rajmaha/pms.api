using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class UserRegistrationDTO
    {
        [Required]
        [DisplayName("Full Name")]
        public string FullName { get; set; }

        [Required]
        [MinLength(3, ErrorMessage = "Login Name should be atleast 3 characters long.")]
        [DisplayName("Login Name")]
        [RegularExpression("^[a-zA-z0-9_]+", ErrorMessage = "Only alphanumeric characters and underscore '_' are allowed.")]
        public string LoginName { get; set; }


        [DisplayName("Status")]
        public int StatusId { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Password should be atleast 6 characters long.")]
        public string Password { get; set; }

        [Required]
        [DisplayName("Confirm Password")]
        [Compare(nameof(Password), ErrorMessage = "Password and Confirm Password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        public int ReferenceUserId { get; set; }



    }
}
