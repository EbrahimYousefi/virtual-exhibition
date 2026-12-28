using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using VirtualExhibition.Core.DomainModels.Setting;

namespace VirtualExhibition.UI.Areas.Admin.ViewModel.Setting
{
    #region ViewModel
    [ModelBinder(BinderType = typeof(MultiFileUploadViewModelBinder))]
    public class MultiFileUploadViewModel
    {
        public MultiFileUploadViewModel()
        {
            ItemsList = new List<FileUploadViewModel>();
        }
        public MultiFileUploadViewModel(IEnumerable<Document> filesList)
        {
            ItemsList = Mapper.Map<List<FileUploadViewModel>>(filesList);
        }
        public List<FileUploadViewModel> ItemsList { get; set; }
    }
    #endregion

    #region ModelBinder
    public class MultiFileUploadViewModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            var result = new MultiFileUploadViewModel();
            try
            {
                var strArr = valueResult.Values[0].Split('?');
                if (strArr != null && strArr.Count() > 0)
                {
                    foreach (var item in strArr)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            var subArr = item.Split('*');
                            if (subArr != null && subArr.Count() > 0)
                            {
                                var extension = Path.GetExtension(subArr[0]);
                                if (extension == ".jpg" || extension == ".png" || extension == ".jpeg" || extension == ".txt" || extension == ".pdf" || extension == ".docx" || extension == ".doc")
                                {
                                    var newItem = new FileUploadViewModel()
                                    {
                                        FileName = subArr[0],
                                        Base64Content = subArr[1],
                                        Id = subArr.Count() == 3 ? new Guid(subArr[2]) : Guid.NewGuid()
                                    };
                                    result.ItemsList.Add(newItem);
                                }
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
