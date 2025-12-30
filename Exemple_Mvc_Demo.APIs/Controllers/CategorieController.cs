using Exemple_Mvc_Demo.Services;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace Exemple_Mvc_Demo.APIs.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CategorieController:ControllerBase
    {

        private ICategorieService _categorieService;

        public CategorieController(ICategorieService categorieService)
        {
            this._categorieService = categorieService;
        }

        //GET: api /<Categorie controller> 

        [HttpGet]
        [EnableCors("AllowOrigin")]
        public ActionResult<IList<string>> Get()
        {
            var categories = _categorieService.CategorieList;
            if (categories == null)
                return NotFound();
            return categories.ToList();
        }
    }
}
