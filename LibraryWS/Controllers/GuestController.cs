using LibraryDTO;
using LibraryWS.LibraryORM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryWS.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        DbContext dbContext;
        UOWRepositories uowRepositories;

        public GuestController()
        {
            this.dbContext = new DbContext();
            this.uowRepositories = new UOWRepositories(this.dbContext,
                                       new UOWCreators());
        }

        [HttpGet]
        public CatalogViewModel GetCatalog()
        {
            this.dbContext.OpenDb();    
            CatalogViewModel catalogViewModel = new CatalogViewModel();
            catalogViewModel.Authors = this.uowRepositories.AuthorRepository.GetAll();
            catalogViewModel.Books = this.uowRepositories.BookRepository.GetAll();
            catalogViewModel.Ganres = this.uowRepositories.GenreRepository.GetAll();
            this.dbContext.CloseDb();
            return catalogViewModel;



        }


    }
}
