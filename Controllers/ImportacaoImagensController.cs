using Microsoft.AspNetCore.Mvc;

namespace Suprimentos.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ImportacaoImagensController : Controller
    {
        private readonly ImportacaoImagensService _importacaoImagensService;
        public ImportacaoImagensController(ImportacaoImagensService importacaoImagensService)
        {
            _importacaoImagensService = importacaoImagensService;
        }
        [HttpPost]
        [ActionName(nameof(GetSASToken))]
        public IActionResult GetSASToken([FromBody]GetSASTokenRequest request)
        {
            return Ok(_importacaoImagensService.GetSASToken(request));
        }
    }
}
