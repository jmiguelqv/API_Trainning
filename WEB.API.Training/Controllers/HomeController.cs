
using Hyland.Unity;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using UnityAPI;
using WEB.API.Training.Models; // Asegúrate de importar tu librería aquí
namespace WEB.API.Training.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Keywords()
        {
            

            return View();
        }

        [HttpPost]
        public ActionResult Keywords(long id)
        {
            var app = (Hyland.Unity.Application)Session["OnBaseApp"];
            ValidateKeywords validateKW = new ValidateKeywords();

            //long id = 2661; // 286; //AP - Purchase Order

            bool limite = validateKW.AmountAboveThreshold(app, id);

            int faltantes = validateKW.POInfoMissing(app, id);

            var result = new KeywordCheckResult
            {
                InputId = id,
                Exists = limite,
                MatchCount = faltantes
            };

            return View(result);
        }


        public ActionResult ActualizarKeywords()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ActualizarKeywords(long id, int cantidad,int anterior)
        {
            var app = (Hyland.Unity.Application)Session["OnBaseApp"];
            UpdateKeywords actualizarKW = new UpdateKeywords();

            //long id = 2661; // 286; //AP - Purchase Order
            //int cantidad = 5;
            //int anterior =1;
            string result;
            try
            {
                actualizarKW.Requestor(app, id);

                actualizarKW.UpdatePOInfo(app, id, anterior, "Quantity", cantidad);

                result = "Requestor ha sido actualizado por Jenny White y la cantidad ha sido actualizado";
            }
            catch
            {
                result = "Keyword No se logra actualizar";
            }

            return View((object)result);
        }

        public ActionResult Listar()
        {
            ViewBag.Message = "Your application description page.";

            var app = (Hyland.Unity.Application)Session["OnBaseApp"];

            ConfigurationItems confItem = new ConfigurationItems();

            List<string> listDocTypes = confItem.GetDocumentTypes(app);

            return View(listDocTypes);
        }


        public ActionResult ConsultaBasica()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ConsultaBasica(string docTypeName, string id)
        {
            var app = (Hyland.Unity.Application)Session["OnBaseApp"];
            GetAccountDocuments query = new GetAccountDocuments();

            //docTypeName = "HR - I-9 Form";
            //id = "2673";

            DocumentList listaDocs = query.GetDocumentsForEmployee(app, docTypeName, id);

            ViewBag.Resultados = listaDocs;
            return View();
        }

        public ActionResult Archivos()
        {
            ViewBag.UploadMessage = TempData["UploadMessage"];
            return View();
        }


        [HttpPost]
        public ActionResult UploadImage(HttpPostedFileBase file, long vendorID, long PONumber, long PoLineNumber, string itemNumber, string descripcion)
        {
            var app = (Hyland.Unity.Application)Session["OnBaseApp"];

            if (file != null && file.ContentLength > 0)
            {
                try
                {
                    using (var image = System.Drawing.Image.FromStream(file.InputStream))
                    {
                        MemoryStream imageStream = new MemoryStream();
                        image.Save(imageStream, System.Drawing.Imaging.ImageFormat.Jpeg);
                        imageStream.Position = 0;

                        string extension = Path.GetExtension(file.FileName).TrimStart('.').ToLower();

                        // Keywords
                        Hyland.Unity.KeywordType poKeyType = app.Core.KeywordTypes.Find("PO Line Number");
                        Hyland.Unity.KeywordType itemKeyType = app.Core.KeywordTypes.Find("Item Number");
                        Hyland.Unity.KeywordType descKeyType = app.Core.KeywordTypes.Find("Description");
                        Hyland.Unity.KeywordType priceKeyType = app.Core.KeywordTypes.Find("Unit Price");
                        Hyland.Unity.KeywordType lIAKeyType = app.Core.KeywordTypes.Find("Line Item Amount");
                        Hyland.Unity.KeywordType QKeyType = app.Core.KeywordTypes.Find("Quantity");


                        List<Keyword> POLine1Info = new List<Keyword>
                {
                    poKeyType.CreateKeyword(PoLineNumber),
                    itemKeyType.CreateKeyword(itemNumber),
                    descKeyType.CreateKeyword(descripcion)
                };

                        List<Keyword> POLine2Info = new List<Keyword>
                {
                    poKeyType.CreateKeyword(PoLineNumber+1),
                    itemKeyType.CreateKeyword(itemNumber),
                    priceKeyType.CreateKeyword(150.32),
                    lIAKeyType.CreateKeyword(150.32),
                    QKeyType.CreateKeyword(1),
                    descKeyType.CreateKeyword(descripcion)
                };

                        Archival importar = new Archival();
                        long newID = importar.StoreNewLoanDocument(app, imageStream, extension, vendorID, PONumber, POLine1Info, POLine2Info);

                        TempData["UploadMessage"] = "Archivo subido exitosamente.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["UploadMessage"] = "Error al subir la imagen: " + ex.Message;
                }
            }
            else
            {
                TempData["UploadMessage"] = "No se recibió ningún archivo.";
            }

            return RedirectToAction("Archivos");
        }

        public ActionResult ExportarDocumentos()
        {

            ViewBag.ExportMessage = TempData["ExportMessage"];
            ViewBag.ExportMessageError = TempData["ExportMessageError"];
            return View("");
        }

        [HttpPost]
        public ActionResult ExportarDocumento()
        {
            var app = (Hyland.Unity.Application)Session["OnBaseApp"];
            TempData["ExportMessage"] = null;
            TempData["ExportMessageError"] = null;
            try
            {

                Document doc = app.Core.GetDocumentByID(10500);

                SaveOutDocument exportarDoc = new SaveOutDocument();
                exportarDoc.SaveDocument(app, doc, "Default");

                TempData["ExportMessage"] = "Archivo exportado exitosamente.";
            }
            catch (Exception ex)
            {
                TempData["ExportMessageError"] = "Error al exportar el archivo: " + ex.Message;
            }
            return RedirectToAction("ExportarDocumentos");
        }


        //[HttpPost]
        //public ActionResult ListarDocumentos()
        //{
            

        //    return View("");
        //}

        public ActionResult ConsultaAvanzada()
        {
            ViewBag.ExportMessage = TempData["ExportMessage"];
            ViewBag.ExportMessageError = TempData["ExportMessageError"];
            return View("");
        }

        [HttpPost]
        public ActionResult ConsultAvanzada()
        {

            var app = (Hyland.Unity.Application)Session["OnBaseApp"];
            TempData["ExportMessage"] = null;
            TempData["ExportMessageError"] = null;
            try
            {
                AdvancedQuery advancedQuery = new AdvancedQuery();
                List<Keyword> keywordList = new List<Keyword>();
                KeywordType keyType = app.Core.KeywordTypes.Find("PO Number");
                keywordList.Add(keyType.CreateKeyword("898"));
                keywordList.Add(keyType.CreateKeyword("888"));
                KeywordType keyT2 = app.Core.KeywordTypes.Find("Invoice Number");
                keywordList.Add(keyT2.CreateKeyword("3330"));

                DataTable dataTable = advancedQuery.AdvancedDocumentQuery(app, "AP - Document Search", keywordList);
                

                TempData["ExportMessage"] = "Procesado exitosamente.";
            }
            catch (Exception ex)
            {
                TempData["ExportMessageError"] = "Error al procesar: " + ex.Message;
            }
            return RedirectToAction("ConsultaAvanzada");
        }

        public ActionResult ConsultAvanzadaMK()
        {

            var app = (Hyland.Unity.Application)Session["OnBaseApp"];
            TempData["ExportMessage"] = null;
            TempData["ExportMessageError"] = null;
            try
            {
                AdvancedQuery advancedQuery = new AdvancedQuery();

                List<Keyword> keywordList = new List<Keyword>();
                KeywordType keyType = app.Core.KeywordTypes.Find("Vendor ID");
                keywordList.Add(keyType.CreateKeyword("142"));
               
                KeywordType keyT2 = app.Core.KeywordTypes.Find("PO Number");
                keywordList.Add(keyT2.CreateKeyword("881"));

                List<Keyword> POKTG1 = new List<Keyword>();
                KeywordType ktpPO1 = app.Core.KeywordTypes.Find("PO Line Number");
                POKTG1.Add(ktpPO1.CreateKeyword(1));


                List<Keyword> POKTG2 = new List<Keyword>();

                KeywordType ktpPO2 = app.Core.KeywordTypes.Find("Quantity");
                POKTG1.Add(ktpPO2.CreateKeyword(5));

                DataTable dataTable = advancedQuery.AdvancedDocumentQuery(app, "AP - Purchase Order", keywordList, POKTG1, POKTG2);



                TempData["ExportMessage"] = "Procesado exitosamente.";
            }
            catch (Exception ex)
            {
                TempData["ExportMessageError"] = "Error al procesar: " + ex.Message;
            }
            return RedirectToAction("ConsultaAvanzada");
        }

        public ActionResult Pokemon()
        {
            ViewBag.ExportMessage = TempData["ExportMessage"];
            ViewBag.ExportMessageError = TempData["ExportMessageError"];
            return View("");
        }

        public ActionResult PokemonList()
        {

            var app = (Hyland.Unity.Application)Session["OnBaseApp"];
            TempData["ExportMessage"] = null;
            TempData["ExportMessageError"] = null;
            try
            {
                List<string> pokemones = new List<string>() {
                    "Bulbasaur",
                    "Ivysaur",
                    "Venusaur",
                    "Charmander",
                    "Charmeleon",
                    "Charizard",
                    "Squirtle",
                    "Wartortle",
                    "Blastoise",
                    "Pikachu",
                    "Raichu",
                    "Ekans",
                    "Arbok"};

                WV_Pokemon.CrearPokemon(app, pokemones);


               TempData["ExportMessage"] = "Procesado exitosamente.";
            }
            catch (Exception ex)
            {
                TempData["ExportMessageError"] = "Error al procesar: " + ex.Message;
            }
            return RedirectToAction("ConsultaAvanzada");
        }


    }

}