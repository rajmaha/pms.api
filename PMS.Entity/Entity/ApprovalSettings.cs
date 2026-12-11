using PMS.Entity.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Entity
{
    /*
        public class ApprovalRoleSetting
        {
            public int Id { get; set; }
            public int PriorityLevel { get; set; }
            public string RoleId { get; set; }
            public ApplicationRole ApplicationRole { get; set; }
            public ICollection<ApprovalModuleSetting> ApprovalModuleSettings { get; set; }
        }
        */
    public class ApprovalModuleSetting
    {
        public int Id { get; set; }
        public string ModuleCode { get; set; }
        public int PriorityLevel { get; set; }
        public string RoleId { get; set; }
        public ApplicationRole ApplicationRole { get; set; }
        public ICollection<Approvals> Approval { get; set; }
    }

    public class Approvals
    {
        public int Id { get; set; }
        public int ApprovalModuleSettingId { get; set; }
        public int IndId { get; set; }
        public DateTime ApprovedDate { get; set; }
        public int ApprovedBy { get; set; }
        public ApplicationUser ApprovedByUser { get; set; }
        public ApprovalModuleSetting ApprovalModuleSetting { get; set; }
    }
}