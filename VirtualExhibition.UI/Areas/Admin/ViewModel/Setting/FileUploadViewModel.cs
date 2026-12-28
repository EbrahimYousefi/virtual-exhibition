using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Setting;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Setting
{
    #region ViewModel
    [ModelBinder(BinderType = typeof(FileUploadViewModelBinder))]
    public class FileUploadViewModel : BaseViewModel
    {
        public FileUploadViewModel()
        {

        }
        public FileUploadViewModel(Document document)
        {
            Mapper.Map(document, this);
        }

        public string FileName { get; set; }
        public string Base64Content { get; set; }
        public string RelativePath { get; set; }
        public string EntityName { get; set; }
    }
    #endregion

    #region ModelBinder
    public class FileUploadViewModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            var result = new FileUploadViewModel();
            try
            {
                var strArr = valueResult.Values[0].Split('?');
                if (strArr != null && strArr.Count() > 0)
                {
                    if (!string.IsNullOrEmpty(strArr[0]))
                    {
                        var subArr = strArr[0].Split('*');
                        if (subArr != null && subArr.Count() > 0)
                        {
                            var extension = Path.GetExtension(subArr[0]).ToLower();
                            if (extension == ".jpg" || extension == ".png" || extension == ".jpeg" || extension == ".mp3" || extension == ".m4a" || extension == ".pdf" || extension == ".txt" || extension == ".doc" || extension == ".docx")
                            {
                                result.FileName = subArr[0];
                                result.Base64Content = subArr[1];
                                result.Id = subArr.Count() == 3 ? new Guid(subArr[2]) : Guid.NewGuid();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            bindingContext.Result = ModelBindingResult.Success(result);
            return Task.CompletedTask;
        }
    }
    #endregion
}
