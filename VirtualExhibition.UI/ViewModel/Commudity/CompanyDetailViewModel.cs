using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.ViewModel.Commudity
{
    public class CompanyDetailViewModel : BaseViewModel
    {
        public string Description { get; set; }
        public string CompanyName { get; set; }
        public string RegistrationNumber { get; set; }
        public string BoardName { get; set; }
        public string CEOName { get; set; }
        public string CEONationalCode { get; set; }
        public string OperationNumber { get; set; }
        public string Mobile { get; set; }
        public string Tell { get; set; }
        public string Address { get; set; }
    }
}
