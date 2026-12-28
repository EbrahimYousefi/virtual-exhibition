using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.UI.Areas.Admin.ViewModel.Commudity;
using VirtualExhibition.UI.Attributes;
using VirtualExhibition.UI.Controllers;
using ZarinpalSandbox;
using static VirtualExhibition.UI.Attributes.AuthorizationAttribute;

namespace VirtualExhibition.UI.Areas.Users.Controllers.Commudity
{
    [Authorization(Type = AuthorizationType.User)]
    [Area("Users")]
    public class PaymentController : BaseController
    {
        private IUserService _userService;
        private IExhibitionService _exhibitionService;
        private IPaymentSevice _paymentSevice;
        private IUnitOfWork _uow;

        public PaymentController(
             IUserService userService,
             IExhibitionService exhibitionService,
             IPaymentSevice paymentSevice,
             IUnitOfWork uow,
             IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _exhibitionService = exhibitionService;
            _paymentSevice = paymentSevice;
            _uow = uow;
        }

        [HttpPost]
        public IActionResult Pay(Guid exhibitionId)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var exhibition = _exhibitionService.GetById(exhibitionId);
                if (exhibition != null)
                {
                    if (exhibition.ExhibitionType == ExhibitionType.OnlinePayment)
                    {
                        var payment = _paymentSevice.GetAll().Where(a => a.ExhibitionId == exhibition.Id && a.UserId == user.Id && a.PaymentStatus == PaymentStatus.Success).FirstOrDefault();
                        if (payment == null)
                        {
                            int code = setPaymentCode();
                            var pay = new Core.DomainModels.Commudity.Payment
                            {
                                Id = Guid.NewGuid(),
                                Amount = exhibition.Price,
                                Code = code,
                                CreatedDate = DateTime.Now,
                                ExhibitionId = exhibition.Id,
                                PaymentStatus = PaymentStatus.Waiting,
                                UserId = user.Id
                            };

                            _paymentSevice.Add(pay);

                            var callBackUrl = Url.Action("Verify", "Payment", values: new { Area = "Users", code = code }, protocol: Request.Scheme);

                            ZarinpalSandbox.Payment zarinPal = new ZarinpalSandbox.Payment((int)exhibition.Price);

                            var response = zarinPal.PaymentRequest("پرداخت تستی هزینه رویداد", callBackUrl).Result;

                            if (response.Status == 100)
                            {
                                _uow.Save();
                                return Json(new { success = true, url = response.Link });
                            }
                            else
                                return Json(new { success = false, message = "پرداخت ناموفق بود" });
                        }
                        else
                            return Json(new { success = false, message = "پرداخت قبلا انجام شده است! لطفا اطلاعات شرکت خود را تکمیل کنید" });
                    }
                    else
                        return Json(new { success = false, message = "برای این رویداد نیازی به پرداخت هیچ هزینه ای نیست! لطفا اطلاعات شرکت خود را تکمیل کنید" });
                }
                else
                    return Json(new { success = false, message = "خطایی روی داده است ! مجددا اقدام کنید" });
            }
            else
                return RedirectToAction("Login", "Account", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        public IActionResult Verify(int code, [FromQuery(Name = "Status")] string Status, [FromQuery(Name = "Authority")] string Authority)
        {
            var model = new PaymentResultViewModel();

            if (string.IsNullOrEmpty(Status) || string.IsNullOrEmpty(Authority) || Status != "OK")
            {
                model.Message = "پرداخت ناموفق بود";
                model.PaymentStatus = PaymentStatus.Failed;
                var payment = _paymentSevice.GetAll().Where(a => a.Code == code).FirstOrDefault();
                if (payment != null)
                    payment.PaymentStatus = PaymentStatus.Failed;

                _uow.Save();
            }
            else
            {
                var payment = _paymentSevice.GetAll().Where(a => a.Code == code).FirstOrDefault();
                if (payment != null)
                {
                    ZarinpalSandbox.Payment zarinPal = new ZarinpalSandbox.Payment((int)payment.Amount);
                    var verificationResponse = zarinPal.Verification(Authority).Result;
                    if (verificationResponse.Status == 100)
                    {
                        model.Message = "تبریک پرداخت با موفقیت انجام شد";
                        model.PaymentStatus = PaymentStatus.Success;
                        model.Price = payment.Amount;
                        model.RefId = verificationResponse.RefId;

                        payment.PaymentStatus = PaymentStatus.Success;

                        var exhibition = _exhibitionService.GetById(payment.ExhibitionId);
                        model.ExhibitionCode = exhibition.Code;
                        model.ExhibitionTitle = exhibition.Title;
                        model.ExhibitionId = exhibition.Id;
                    }
                    else
                    {
                        model.Message = "پرداخت ناموفق بود";
                        model.PaymentStatus = PaymentStatus.Failed;

                        payment.PaymentStatus = PaymentStatus.Failed;
                    }

                    _uow.Save();
                }
                else
                {
                    model.Message = "پرداخت ناموفق بود";
                    model.PaymentStatus = PaymentStatus.Failed;
                }
            }

            return View(model);
        }

        private int setPaymentCode()
        {
            int code = 0;

            var existCode = _paymentSevice.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
                code = _paymentSevice.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
            else
                code = 100001;

            return code;
        }
    }
}
