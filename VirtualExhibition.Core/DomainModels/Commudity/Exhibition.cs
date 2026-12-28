using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using VirtualExhibition.Core.DomainModels.Blog;
using VirtualExhibition.Core.DomainModels.Setting;

namespace VirtualExhibition.Core.DomainModels.Commudity
{
    public class Exhibition : BaseEntity
    {
        public string Title { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ExhibitionType ExhibitionType { get; set; }
        public float Price { get; set; }

        public virtual ICollection<User> Users { get; set; }
        public virtual ICollection<Payment> Payments { get; set; }
        public virtual ICollection<News> News { get; set; }
    }

    public enum ExhibitionType
    {
        [Display(Name = "رایگان")]
        Free,
        [Display(Name = "پرداخت آنلاین")]
        OnlinePayment
    }
}
