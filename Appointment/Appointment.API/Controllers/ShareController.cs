using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Appointment.API.Controllers
{
    /// <summary>İşletme sayfası bağlantıları: /i/{işletme No}</summary>
    [ApiController]
    public class ShareController : ControllerBase
    {
        private readonly IBusinessServices _businessService;
        private readonly ShareOptions _options;

        public ShareController(IBusinessServices businessService, IOptions<ShareOptions> options)
        {
            _businessService = businessService;
            _options = options.Value;
        }

        /// <summary>Paylaşılacak bağlantı ve hazır metin.</summary>
        [HttpGet("api/businesses/{id:int}/share")]
        public async Task<ServiceResponse<BusinessShareDto>> GetShare(int id)
        {
            var business = await _businessService.GetBusinessByIdAsync(id);
            return ServiceResponse<BusinessShareDto>.Ok(new BusinessShareDto
            {
                Url = _options.BusinessUrl(Request, id),
                Title = business.Name,
                Text = $"{business.Name} işletmesinden online randevu alın:"
            });
        }

        /// <summary>
        /// Bağlantı tarayıcıda açıldığında gösterilen sayfa: uygulamayı açar, yüklü değilse mağazaya yönlendirir.
        /// Uygulama bağlantıyı kendisi karşılıyorsa (Universal / App Links) bu sayfaya hiç gelinmez.
        /// </summary>
        [HttpGet("i/{id:int}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<ContentResult> Landing(int id)
        {
            try
            {
                var business = await _businessService.GetBusinessByIdAsync(id);
                return Html(SharePage.Render(business, _options, Request), StatusCodes.Status200OK);
            }
            catch (NotFoundException)
            {
                return Html(SharePage.RenderNotFound(), StatusCodes.Status404NotFound);
            }
        }

        [HttpGet(".well-known/apple-app-site-association")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult AppleAppSiteAssociation()
        {
            if (string.IsNullOrWhiteSpace(_options.AppleTeamId)) return NotFound();
            return new JsonResult(new
            {
                applinks = new
                {
                    details = new[]
                    {
                        new
                        {
                            appIDs = new[] { $"{_options.AppleTeamId}.{_options.IosBundleId}" },
                            components = new[] { new Dictionary<string, string> { ["/"] = "/i/*" } }
                        }
                    }
                }
            });
        }

        [HttpGet(".well-known/assetlinks.json")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult AssetLinks()
        {
            if (_options.AndroidCertFingerprints.Length == 0) return NotFound();
            return new JsonResult(new[]
            {
                new
                {
                    relation = new[] { "delegate_permission/common.handle_all_urls" },
                    target = new Dictionary<string, object>
                    {
                        ["namespace"] = "android_app",
                        ["package_name"] = _options.AndroidPackage,
                        ["sha256_cert_fingerprints"] = _options.AndroidCertFingerprints
                    }
                }
            });
        }

        private ContentResult Html(string html, int statusCode) =>
            new() { Content = html, ContentType = "text/html; charset=utf-8", StatusCode = statusCode };
    }
}
