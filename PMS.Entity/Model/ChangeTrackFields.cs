using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Model
{
    //public interface IChangeTrackFields
    //{
    //    public bool IsApproved { get; set; }
    //    public DateTime CreatedDate { get; set; }
    //    public DateTime ChangedDate { get; set; }
    //    public DateTime ApprovedDate { get; set; }

    //    public int CreatedBy { get; set; }
    //    public User CreatedByUser { get; set; }
    //    public int ChangedBy { get; set; }
    //    public User ChangedByUser { get; set; }
    //    public int ApprovedBy { get; set; }
    //    public User ApprovedByUser { get; set; }
    //}


    public class ChangeTrackFields
    {
        public bool IsApproved { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ChangedDate { get; set; }
        public DateTime ApprovedDate { get; set; }

        public int? CreatedBy { get; set; }
        public string CreatedByUser { get; set; }
        public int? ChangedBy { get; set; }
        public string ChangedByUser { get; set; }
        public int? ApprovedBy { get; set; }
        public string ApprovedByUser { get; set; }
    }

    public class ChangeTrackFieldsNew
    {
        public bool IsApproved { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ChangedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public int? CreatedBy { get; set; }
        public ApplicationUser CreatedByUser { get; set; }
        public int? ChangedBy { get; set; }
        public ApplicationUser ChangedByUser { get; set; }
        public int? ApprovedBy { get; set; }
        public ApplicationUser ApprovedByUser { get; set; }
        public bool IsActive { get; set; }
    }
}
