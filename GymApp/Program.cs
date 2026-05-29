namespace GymApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();

            #region MVC Architecture

            #region Intro 
            /*
                   MVC hya tri2a btsa3dna anna n3ml Archetictual Pattern 
                   al Archetictual Pattern de tri2a l tnzem al files w azay y2dro yklmo b3d .. w kol file fel project 
                   y3nl al wzefa bta3to 

                  ma kbl al MVC : 
                  kan visual studio by3ml web 3n tri2 drag and drop .. msln drag button -> a3ml al code bta3o -> whkza al ba2i 
                  w da kan mo4klto ano byt5zn f file wa7d bs kol 7aga 
                  kan SQL bytktb m3 HTML , CSS , Js , C# kolo m3 b3do f file wa7d .. w d kan bys3b gdn al (test - mintabilty)

                  fa al MVC 7lt al mwdo3 b2nha t3ml Architectal Pattern b7is yt2sm al project l files .. w kol file leh al function 
                  bta3to bs + ano y5li al files de ttklm m3 b3dha 
                 */
            #endregion

            #region HTTP in MVC 
            /*
               fel tbi3y an al Request byygy mn al Clint Browser (front-end) 
               wel response yrg3 mn al Server side (back-end) as ano (veiw() in MVC) da fel a8lb 
             
               wlakn....
               s3at fel MVC Project ana b7tag a return Json file .. example in real case 
               ana 3ndy page html feha two drop menu .. wa7da for category and another to Proudacts 
                .. el Category lazem a5tar 7aga al awl 34an al proudact t4t8l .. 8ir kda al proudact is Empty menu 
             
              fa ana awl mra bygily request fel MVC brg3 response bel View() aly hya al HTML page 
              bs f tany response ana m7tag a return data tro7 tt5zn fel Drop menu aly hya al proudact 
              fa bb3t fel response -> json file gwah al data aly htt5zn fel drop menu de 

              y3ne al js htb3t request -> fa al Controller aly gwah al action aly gylha request .. ht retutn json file 
              fa al js ta5od al data de t7otha gwa al proudacts menu 

              fel a8lb brdo al HTML (browser) (request) <--> C# (server) (response) byt3amlo m3 b3d fel request and response 
              bs al HTML by3rf yt3aml m3 two methods (GET - POST) 
              y3ne ya a5od mnk ya server data -> get -> al server yb3t veiw gwah al (model = data) zy kda veiw(model)
              ya hb3tlk ana ya server data -> post -> wel data de btb2a gya ll server f hy2t Form .. al form da gwah inputs w zorar .. btdos 3la al sorar ywde al m3lomat ll server 
              
             kman al js (browser) (request) <--> c# (server) (response) byt3amlo m3 b3d fel request and response 
             we; JS by3rf yt3aml m3 all methods (GET - POST -PUT -DELETE) 
              
             */
            #endregion

            #region MVC - Big Idea (Visual)
            /*
              MVC -> Model , veiw , controller 
              controller -> by handle al request wel response bto3i 
              model -> al data nfsha aly btro7 w tegy fel request and response (database)
              view -> al response aly byr3 bel data k html page 

              flow : 
              browser sent request -> controller take request -> byst5dm al Action aly gwah thndle al request w tghz al model (data) 
              -> fa al controller yb3t al data de ll veiw -> al view yrg3 al response ll browser 
             */
            #endregion

            #region The Request Life Cycle 
            /*
              Browser make a request -> ksetral bystlmo ( local web server) -> request y3de 3la al Middlewares -> 
              y3de 3la al routing -> 34an y4of hwa hy5o4 3la anhe Controller b anhy action -> y4of lw fel action da paramter fa y3ml ModelBinding
              -> al action y2om b4o8lo -> yzbt al model aly hyrg3 fel response -> al response yrg3 ll view -> al veiw tb3to as html page ll browser

             w klamna hykon mn awl al Model Binding -> l7d al veiw aly bytb3t fel response 
              
             */
            #endregion

            #region Files in my MVC project 
            /*
              Connected services : 
              lw btklm ay external service btban 3ndk hna zy ank btklm database , cloude service whkza , external api 
              htla2ihom zhren 3ndk fel project hna w2t al runtime

              Dependancies : 
              fehom al Packegs al ghza aly hst5dmha fel project bta3e 
              3nde two Backeges bynzlo by defult : 
              microsoft.NETCore.app -> 5as bel console app bta3 al Kestral (local web server)
              microsoft.aspNETCore.app -> kolha liberaries 5asa bel web 
              
               al ba2i ana 3arfo .. 
             */
            #endregion

            #endregion

            #region GYM System Requirments 

            #region Modules (pages)
            /*
              - Login Page 

              - Home Page/ DashBoard -> a7sa2yat w m3lomat -> Admin only can access 
                (Total members , Active Members , Trainers , Session state )

              - Members inside the system (personal info , address , profile pic , health record , phoneNo , Join Date) (CRUD opetations)
              - Trainers 
              - Sessions (yoga - mma .. )
              - Plans (basic - stander - premuim)
              - MemberShip (3dwyat)
              - Session Schedule 
              - Logout Page 

              hn4t8l fel session de 3la al Plan Modules .. ntb2 3leh consepts al MVC 
             */
            #endregion

            #endregion

            #region Plan Module 
            /*
              34an tbne s7 -> abd2 mn t7t lfo2 
              1- h3ml al Modle (class) bta3e al awl gwa folder al models 
              2- 3ayz a3ml Configure 3la al model (validations) -> flunt api 
                 - b install al nuget Backeges -> sql , tools 
                 - make Configurations folder 
                 - make Context folder 34an a48l al DataBase 
                 - make Migration about Plan Model 

              3- make Controller aly gwah al Actions 
                 - make new Controller -> controller folder = add new controller 
                 - make actions in Controller ..al actions gwahom byt3amlo m3 al model (al data aly fel database)

              y3ne abne al Database , b3d kda al Controllers , b3d kda al Veiws .. 
             */
            #endregion

            #region Views Template 
            /*
              1- install template in dawenload 
              2- inside my project in WWWroot -> css folder (delete file) -> in js folder -> (delete file) -> delete folder (Lib)
              3- copy CSS files in Template -> past it in CSS folder inside WWWroot .. nfs al klam in JS  
                 kman copy image folder and Paste it in WWWroot 
              
              (kda ana ay files m7tag al project bta3y y2raha = bfdy al WWWroot -> b7othom feh)
             ==============================================================================================
              in program al defult page aly bt7ml ->   pattern: "{controller=Home}/{action=Index}/{id?}");

              4 - d5lt gwa al Controller -> HomeController -> fdet feh al 7gat al zyada w sbt feh bs al two actions aly feh (index - Privecy)
                  hla2i al Two Actions dol f folder al View 

              5- fel Veiw folder feh Two files -> d5lt gwa al index -> ms7t aly gwah -> 7tet code al index (mn al template) aly ana nzlot mkan al code al adem gwa al index
                 kda lma a run -> fa awl page bel Defult htft7 -> Home/Index -> fa t7ml al index veiw (bel code aly ana 7teto gdid)
                 fa yban web page kda 

             =================================================================================================
              lw git a3ml Home/index fel Url tany (b3d ma 3mlt run awl mra) -> al page mt7ml4 b4kl slem tb leh ?? 
              = al Code aly anta 3mltlo Copy Paste gwa al index Veiw .. bykr2 mn mkan 8lt 
              ..  <link rel="stylesheet" href="./css/bootstrap.min.css" />
              ..  <link rel="stylesheet" href="./css/style.css" />
              de awl mo4kla 
              
              tany mo4kla .. hl anta mot2kd an al MiddleWare al ms2ola 3n al Assets (Files) 48ala wla l2 ?? 
              = fel program : 

              app.MapStaticAssets() -> de middleware al ms2ola 3n any 22dr akr2 al Assets (files)

              app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                           .withStaticAssets() ; 

               fa anta lma bt3ml b3d al run -> tktb fel url Home/Index w t run tany -> al veiw m4 bytl3 mzbot 
               da bsbb al -> withStaticAssets() ; 
              aly hya m3nha ana h run f awl request bs bel static file (aly hwa al code aly gwa al veiw) w 
              lw 3mlt new request tany m4 h run m3ak zy awl request (defult)
             l2no bybd2 y2ra al files 3ndk m4 byla2i al files de asasn : 
              ..  <link rel="stylesheet" href="./css/bootstrap.min.css" />
              ..  <link rel="stylesheet" href="./css/style.css" />

              fa ana 34an a2dr a48l al sytle bta3y f kol request ana b3mlo .. 
              = lazm a handle al path nfso bta3 al style (css) wel (Js) 3ndy b al path bta3 al WWroot 
              y3ne b2ol ll project kol al files bta3te t2dr t2ra mnha aly anta 3ayzo (w kolo gwa al WWroot)

              fa yb2a 
                ..  <link rel="stylesheet" href="./css/bootstrap.min.css" />
              ..  <link rel="stylesheet" href="./css/style.css" />
             
              into :
               ..  <link rel="stylesheet" href="~/Css/bootstarb.min.css" />    // ~ -> m3naha (gwa al WWWroot)
              ..  <link rel="stylesheet"~/css/style.css" />

             kda kol m3ml new request -> aktb fel URL -> Home/Index -> hy7ml m3aya bnfs al style (css) mn 8ir ma yboz 
             bs al swr m4 48ala .... anta fhmt b2a 
             path al swr aly f code al index veiw -> m4 mrbot b path al files aly by2ra mno al project nfso (WWWroot)
             
              fa aro7 gwa al Index View code -> kol image : 

              <img src="./images/logo.jpg" alt="" />
              into : 
               <img src="~/images/logo.jpg" alt="" /> ( ~ -> WWWroot ) 
             */

            #region Summary 
            /*
              Hwa f awl request by7ml al veiw bta3 al index l2no al defult path .. by7mlo mn WWWroot 
              bs da awl request bs 
              fa lw 3mlt new request -> Home/index 
              m4 hy2ra mn al WWWroote al files (css / js / images) -> fa al 4kl yb2a bayz 
              fa ana rbt al css / image gwa al index view file bel WWWroot 
              b7is kol ma a3ml new request = yro7 y2ra mn al WWWroot fa y4t8l m3aya 3ady  
             */
            #endregion

            #endregion

            #region Layouts 
            /*
              abl conspt al Layout : 
              ana 3mlt View (html page) ll action index aly gwa Plan Controller 
              - get gwa al Action index inside Plan Controller 
              - right click -> add veiw -> Razor veiw 
              - al veiw folder b2a gwah folder plan -> gwah al view file .. ktbt gwah HTML 
              = lma a run wel kestral ybne al APP = in url -> Plan/Index -> hywdine 3la al Html page bta3t al Plan/index

              Consept al Layout : 
              al Layout da 34an lw 3ndy component mo4trk ben aktr mn view .. m3od4 akrr feh l2 hwa common ben kol al veiws aly 3ndy
              y3ne : 
              lma kont b run -> kont bla2i f page al home (home/index) -> navpar fo2 + footer feh klam 
               nfs al klam lma kont b5o4 3la page al plan (plan/index) -> navpar fo2 + footer feh klam 

              fa navpar fo2 + footer feh klam dol Components sabta 3ndy f kol al veiws 
              tb btb2a fen al Components al sabta de ? 
              = in veiw folder -> shared folder -> gwah files zy _veiwimports -> da gwah (navpar  + footer feh klam )
            
             tb da leh defult asln f ay veiw ana b3mlo -> l2nk wnta bt creat veiw -> fa anta btigy 3nd al Action 
             w t3ml Create veiw -> gwah option asmo defult layout = true .. da m3nah ano hynfz al layout aly fel Shared folder 
             once anta creat al veiw bta3k 
             fa b2a 3ndk inside al veiw folder -> al view file aly anta 3mlto 3la action mo3yna (bel defult layouts btat3o)

             tb 34an a4elha -> bagy 3nd al veiw bta3y aly gwa folder al veiw -> bktb Layout = null
              aw lw 3ayz ynfz layout sabta tanya -> Layout - "name of layout"

              fa ana fel Shared folder ana b3ml al standerd layouts (components) aly b7tagha fel veiw pages bta3te twfern l ktabt al code wel w2t
              yb2a al fkra al 3ama : 
              ana lw 3ayz asbt 7aga fel veiws 3ndy kolha -> m4 h7tag a3mlhom kol mra f kol veiw 
              ana h7ot al Components de gwa al shared folder de .. sbt msln nav par w footer f kol al view 
               wel body b2a hwa aly a8ir feh 3la 7sb kol veiw 
             */

            #region How to use Layouts in your Project
            /*
              ana fel view folder -> home -> index .. kont katb HTml code as ano defult page htft7 m3aya 
              ana b2a 3ayz mn al page de al nav bta3ha + al footer bta3ha ykon common btween all veiws 3nde fel project
              fa h3ml eh ? 
              - hagy 3nd al shared folder -> _veiwimports -> w ams7 kol aly fel layouts 
                whseb bs al Div aly gwaha @RenderBody() .. wh2ol leh
              
              - ha5od al nav aly fel Home index a4elha mn al home w7otha fel _veiwimports 
              - ha5od al footer aly fel home index a4elha mn al home w7tha fel _veiwimports 
              
              fa kda eh aly asb7 gwa al _veiwimports ? 
              al nav bar wel footer aly m7tag asbthom + @RenderBody()
              eh al @RenderBody() ? 
              hwa al veiw aly hytnfz w2t al run time .. y3ne 3mlt run l plan index aly gwa al veiw folder 
              
              fa al nav par wel footer kda kda sabten 
              wel body aly gwa al Plan index (code html) -> hyro7 gwa al _veiwimports -> 3nd al @RenderBody() yt5zn gwha fa y7ml kman al body bta3 al plan/index

              kda ana 3mlt eh ?? 
              5let f kol view ana b3mlo inside view folder (aly hyzhr as html page) -> 5let feh al body bta3o bs (al 7aga al mo5tlfa f kol veiw)
              w sbtt fel layout _veiwimports -> al nav bar wel footer -> al 7gat al sabta .. bdl ma aktbha fel veiw brdo wkrrha 

            fa ana kda : 
            home/index -> ht7ml al body bta3ha al mo5tlf + al layouts al sabten fel _veiwimports  (navbar + footer)
            plan/index -> ht7ml al body bta3ha al mo5tlf + al layouts al sabten fel _veiwimports  (navbar + footer)

              parctce 3la klamy .. vedio part 5 .. from 10:00 to 15:00 
              ana bs 3ndy mo4kla an al _veiwimports mo5tlfa 3n aly mwgoda fel vedio 
             */
            #endregion

            #endregion

            #region Plan [Index & Details] Veiws 

            // hn3ml al views bto3 al two actions (index- details) aly fel Plan Controller 

            #region Index Veiw 
            /*
              1 - h creat new view ll index action 
                 - gwa al plan controller -> index action -> right click -> new veiw 
                 kda m3nah -> lma aro7 ll action de (Plan/Index) = y3rdle al veiw bta3ha (HTML Code) 

              2 - inisde index.cshtml -> h add code gahez .. bs ha5od mno aly gwa al Main bs (al goz2 al mot8ir al 5as bel veiw) .. l2n al ba2i mtsbt fel _layout

              3 - inside index.cshtml -> @model IEnumerable<Plan> 
                - l2ne h4t8l 3la kza plan w hlf 3lehom fa 34an kda ast5dmt IEnumreable interface for itterations 

              4 - lma a3ml Run -> w fel Url aktb -> Plan/index 
                  hywdine ll veiw bta3 action index aly hwa index.cshtml 
                gwah -> card plan wa7da feha bynat defult (gya m3 al code Html gahez)
             ==========================================================================================
             - ana awl 7aga 3ayzha : an lw feh plan -> a3rdha .. lw mfe4 = no plan avelable 
               w da 3la 7sb al Database wel data feha hl hya fadya wla feha 7aga ..
               azay a3ml al klam da : (Hktb Code C# inside al Html Bta3e)

               1 - inside index.cshtml 
                if(@Model is not null && model.Any())
                    {
                        // a3rd div feha al plan card 3ady
                    }
                 else 
                    {
                       // a3rd div feha an al plan is not avilable 
                    }

               2 - fa get fel data base dft 3 rows gwa table al Plan .. w 3mlt run tany 
                   34an feh data -> fa 3rd al plan card(bs only one paln card) + (fel plan card defult static info aly gya mn al HTml m3ah)
             ==========================================================================================
              - ana 3ayz a7l al mo4klten dol : 
                lw 3mlt aktr mn plan card fel database -> y3rdhom kolhom 
                + y3rdhom bel data aly ana hd5lhalo mn al Plan Class bta3e .. m4 mogrd static data .. l2 3ayzha data mot8ira

              1 - inside index.csHtml 
                 if(@Model is not null && model.Any())
                    {
                        @foreach (var Plan in Model)    // zwdt foreach bs tlf 3la kol al plans t3rdhom 
                        {
                             // a3rd div feha al plan card 3ady
                        }
                        
                    }
                 else 
                    {
                       // a3rd div feha an al plan is not avilable 
                    }
             
              2 - fel card nfso ana 3ayz a render al data (y3ne a5leha dynamic) : 
                  
              <div class="card-header text-white text-center py-4 @(Plan.IsActive ? "bg-primary-color":"bg-secondary") ">
              <h4 class="mb-0">@Plan.Name</h4>
              <div class="display-4 fw-bold text-primary-color">@Plan.Price.ToString("c")</div>
              <strong>Duration:</strong> @Plan.Duration
              <p class="small">@Plan.Description</p>
              
            y3ne ana bdlt kol static data -> @model.(properties inside plan class aly already 3ndo data gwa al database b3d ma 3mltlo Configure)
            =============================================================================================================
               <a href="\Plan\Details\@Plan.Id" class="btn btn-outline btn-sm">
               <a href="\Plan\Edit\@Plan.Id" class="btn btn-outline btn-sm flex-fill">
              
             de 7aga asmha "Anchor" y3ne button lma bdos 3leh bywdene 3la veiw tanya 
             fa hna f al plan Cards 3ndy Button asmo Details .. lma ados 3leh 3ayzo ywdene 3la al action aly ashma details 
             aly gwa Controller Plan .. hya btst2bl mne id 

             fa 3mltlha Anchor ->   <a href="\Plan\Details\@Plan.Id" class="btn btn-outline btn-sm">
             m3nah an fel web lma aktb plan/index (3nde feha 3 plan cards ) -> dost 3la first card (id = 1)
             hro7 fel Action aly asmha details inside plan Controller -> hl2e al Id aly gwaha = 1 

             tb dost 3la al second card = id inside Details Action = 2 .. whkza 

             fa ana lma ados 3la details button aly gwah al anchor aly hywdene 3la 7aga mo3yna .. 3ayzo ywdene 3la view gdid 
             fa hage 3nd action al Details -> add new veiw -> fel veiw folder hla2i Details.cshtml file at3ml -> 7ot gwah al HTml Code Copy past 
             = lma tdos 3la al button aly feh Anchor -> hywdik 3la al View bta3 al Details 
             
            ==============================================================================================================
               @if (Plan.IsActive)
                                        {
                                            <button type="submit" class="btn btn-outline-danger btn-sm w-100">
                                                @* Display If No Plan is inactive*@
                                        }
                                        else
                                        {
                                            <button type="submit" class="btn btn-outline-success btn-sm w-100">
                                               
                                                @* Display If No Plan is Active*@
                                            </button>
                                        }
                hna ana 3mlt fel plan Card an lw al Card is active a2dr a3mlo inActive wel3ks  
             */
            #endregion

            #region Details Veiw 
            /*
              nfs al klam aly 3mlto f veiw al Index belzbttt 
              note : swa2 fel index.csHtml or Details.csHtml -> kol al C# Code aly hytktb = 3ndo al comment bta3o gahez
              fo2ih 
             */
            #endregion

            #endregion

            #region VeiwStart & VeiwImports 

            #region _ViewStarts
            /*
                  fen al klam aly by2ol any hst3ml al Layout By Defult? 
                  inside _VeiwStart file inside Veiw folder : 
                  m3nah eh al file de -> an ay logic bel C# 3ayz ttb2o 3la kol al veiws aly 3ndk awl ma t3ml run = 7oto fel _VeiwStart

                  kman htla2i gwah : 
                   Layout = "_Layout"; // y3ne kol al veiws awl ma a3ml run by defult tst5dm al _Layout (aly feh al navbar wel footer sabten)
                   wmn 8ir al file _VeiwStart -> lw git 3mlt run ll veiws htl2i al donya bayza 
                 */
            #endregion

            #region _ViewImports 
            /*
              file _VeiwEmports 
              da file 34an abd2 a3ml Using namespace globl 3la mostwa kol al Veiws aly 48alen 3ndy 
              y3ne : 
              lma kont bst5dm fel IndexcsHtml file -> @model IEnumerable<Plan>
              aw fel DetailscsHtml -> @model Plan 
              kano bytktbo fo2 5als .. 34an a4t8l 3la al plan model ... tb hwa 3rf y2ra azay mn Folder al Modles aly gwah al Plan ?? 
              = gwa file al _ViewImports -> @using GymApp.Models  
              y3ne lma a3ml run al Veiw bta3e y2dr y2ra mn folder al Models aly gwah al Plan class  
             */
            #endregion

            #endregion

            #region Tag Helpers 
            /*
              de 4wyt attribute al Asp.net 3mlahom 34an lw m4 3arf aktb HTML tags fa btshl 3lya al donya 4wya 

              ex fel project hna : 
             ana 3mlt bdl ma aktb fel url fa ywdene 3la veiw al plan -> plan/index 
             5let al navbar y wdene 3la nfs al veiw -> lma bdos 3la Plans -> ywdene plan/index (w ast5dmt al Tag helpers)
            tb h3ml kda azay ?? 
            
            1 - al Nav bar fel _Layout.csHtml aly fel Veiw folder 
              <a class="nav-link  px-3 py-2 mx-2 fw-bolder fs-5" aria-current="page" href="#">Plans</a>
             into : 
              <a class="nav-link  px-3 py-2 mx-2 fw-bolder fs-5" aria-current="page"asp-controller="Plan" asp-action="Index">Plans</a>
             
             8irt al Controller = plan wel action = index .. w 3mlt kda bel Tag helpers bta3t al ASP.NET  
             fa kda lma ados 3la al navbar y wdine 3la al rout plan/index .. fa ynfz al veiw bta3 al index.cshtml aly gwa al veiwFolder

             nfs al klam h3mlo fel Home -> lma ados 3leha fel navbar ywdene 3la page al Home dbl mktb Home/index
             
               <a class="nav-link active px-3 py-2 mx-2 fw-bolder fs-5" aria-current="page" href="#">Home</a>
            into : 
              <a class="nav-link active px-3 py-2 mx-2 fw-bolder fs-5" aria-current="page" asp-controller="Home" asp-action="Index">Home</a>

             al tagHelper da extention ana bst5dmo hwa nazl fel Debendances m3 al project 3ady by defult
             bs ana b3mlo using .. w b3mlo using gwa al _ViewImports 
            kda : @addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
            da m3nah any a2dr ast5dm al Tag Helpers bta3 al ASP.net gwa al Html Code (tags)
             */
            #endregion
        }
    }
}
