using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace VirtualExhibition.Core.DomainModels.Setting
{
    public class Document : BaseEntity
    {
        public string FileName { get; set; }
        public string OriginName { get; set; }
        public string EntityName { get; set; }
        public Guid RelatedId { get; set; }
        public DocumentType DocumentType { get; set; }
    }

    public enum DocumentType
    {
        GalleryImage,
        CoverImage,
        ProfileImage,
        File,
        CompanyLogo,
        Audio
    }
}
