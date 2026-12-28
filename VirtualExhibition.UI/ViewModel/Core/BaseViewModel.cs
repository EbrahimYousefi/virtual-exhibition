using Agrin2.Helper.UIHelper.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace VirtualExhibition.UI.ViewModel.Core
{
    public class BaseViewModel
    {
        public BaseViewModel()
        {
            Id = Guid.NewGuid();
        }

        [Required]
        [DoNotShow]
        public Guid Id { get; set; }

        [Agrin2GridWidth(Value = "60px")]
        public int RowIndex { get; set; }
    }
}
