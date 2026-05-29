using GymApp.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApp.Controllers
{
    public class PlanController : Controller
    {
        // we will make 2 actions (index , Details)
        private readonly GymDbContext dbContext = new GymDbContext();

        // first action  
        public async Task <IActionResult> Index()
        {
            var plan = await dbContext.Plans.ToListAsync();

            return View(plan);
        }

        // second Action 
        public async Task<IActionResult> Details(int id)
        {
            var plan = await dbContext.Plans.FirstOrDefaultAsync(p=> p.Id == id);

            if (plan == null)
                RedirectToAction(nameof(Index));

            return View(plan);
        }

        #region Explain 
        /*
          awl 7aga ana 3ayz a3ml two actions -> index , Details 
          index -> 34an agib kol al plans aly 3nde mn al database 
          Details -> 34an agib plan b3ina (by this id)

          fa awl 7aga 3mlt object mn al context bta3e 34an agib aly ana 3yzo mn al database bta3te 
          note : ana m4 hst5dm al tri2a de b3d kda : 
            private readonly GymDbContext dbContext = new GymDbContext();
         
          l2n ana kda b5l2 object kol mra lma a3ml Controller .. y3ne lw 3nde 100 controller = 100 object of Context 
          fa hnb2a nst5dm 7aga asmha -> Dependancy Injection 

          in first action : 
          ana gbt kol al plans w 7tthom f tolist() 3ady 4o8l EF core -> b3d kda 7tthom fel view() 
          aly zad bs 7war aL Async , awit da 

          second Action : 
          ana gbt mn al database awl 7aga ht match al id aly hygily 3la al action bta3te .. hyygy mn al 5 amakn aly kont 4r7thom (url, route ....)
          w 3ml validation : 
          lw ml2t4 al id da (plan ==null) -> rg3ne 3la action al index tany 
          y3ne k2ni mt7rkt4 mn al veiw bta3e .. aly hwa 3la al index asln 
          b3d kda momken a3ml action tany ywdine 3la view() al not found 
          else 
          hy return al veiw() al 5as b action Details -> veiw(paln) -> hywdine 3la al plan of id kza  
         */
        #endregion
    }
}
