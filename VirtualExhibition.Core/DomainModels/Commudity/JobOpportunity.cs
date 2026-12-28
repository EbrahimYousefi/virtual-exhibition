using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using VirtualExhibition.Core.DomainModels.Setting;

namespace VirtualExhibition.Core.DomainModels.Commudity
{
    public class JobOpportunity : BaseEntity
    {
        public string Title { get; set; }
        public string Field { get; set; }
        public string Description { get; set; }
        public int Number { get; set; }
        public Gender Gender { get; set; }
        public Degree Degree { get; set; }
        public DateTime? Deadline { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }

        public User User { get; set; }
    }

    public enum Gender
    {
        [Display(Name = "مرد")]
        Man,
        [Display(Name = "زن")]
        Female,
        [Display(Name = "زن / مرد")]
        Both
    }

    public enum Degree
    {
        [Display(Name = "زیر دیپلم")]
        HighSchool,
        [Display(Name = "دیپلم")]
        Associate,
        [Display(Name = "فوق دیپلم")]
        AssociateDegree,
        [Display(Name = "کارشناسی")]
        BachelorDegree,
        [Display(Name = "کارسناسی ارشد")]
        MastersDegree,
        [Display(Name = "دکتری")]
        PhdDegree,
        [Display(Name = "سایر")]
        Other
    }
}
