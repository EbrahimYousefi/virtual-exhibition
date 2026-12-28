using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using VirtualExhibition.Core.DomainModels.Setting;

namespace VirtualExhibition.Core.DomainModels.Commudity
{
    public class Payment : BaseEntity
    {
        public float Amount { get; set; }
        public int Code { get; set; }
        public PaymentStatus PaymentStatus { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [ForeignKey("Exhibition")]
        public Guid ExhibitionId { get; set; }

        public User User { get; set; }
        public Exhibition Exhibition { get; set; }

    }

    public enum PaymentStatus
    {
        [Display(Name = "منتظر پرداخت")]
        Waiting,
        [Display(Name = "موفق")]
        Success,
        [Display(Name = "ناموفق")]
        Failed,
    }
}
