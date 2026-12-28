
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Setting;

namespace VirtualExhibition.UI.ViewModel.Core
{
    public class DocumentViewModel : BaseViewModel
    {
        public string FileName { get; set; }
        public string RelativePath { get; set; }
        public string EntityName { get; set; }
        public Guid RelatedId { get; set; }
        public DocumentType DocumentType { get; set; }
    }
}
