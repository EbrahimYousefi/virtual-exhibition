using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using VirtualExhibition.Core.DomainModels.Blog;
using VirtualExhibition.Core.DomainModels.Commudity;

namespace VirtualExhibition.Core.DomainModels.Setting
{
    public class User : BaseEntity
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CompanyName { get; set; }
        public string RegistrationNumber { get; set; }
        public string BoardName { get; set; }
        public string CEOName { get; set; }
        public string CEONationalCode { get; set; }
        public string OperationNumber { get; set; }
        public string Mobile { get; set; }
        public string Tell { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public int Code { get; set; }
        public bool IsConfirmed { get; set; }
        public bool IsApproved { get; set; }
        public UserType UserType { get; set; }

        [ForeignKey("Exhibition")]
        public Guid? ExhibitionId { get; set; }

        public Exhibition Exhibition { get; set; }
        public Company Company { get; set; }
        public Payment Payment { get; set; }
        public virtual ICollection<News> News { get; set; }
        public virtual ICollection<JobOpportunity> JobOpportunities { get; set; }
    }

    public enum UserType
    {
        [Display(Name = "ادمین")]
        Admin,
        [Display(Name = "کاربر")]
        User
    }
}
