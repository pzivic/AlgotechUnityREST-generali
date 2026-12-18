// ============================================================================
// Autor:           Predrag Živić
// Datum kreiranja: 26.11.2026
// Naziv:           Tipovi dokumenata
//
// Opis: Upravljanje tipovima dokumenata u REST API-ju.
//
// Istorija izmena: 
// 26.11.2026 Inicilajna verzija
// ============================================================================

using AlgotechUnityREST_generali.Models;
using Hyland.Unity;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;


namespace AlgotechUnityREST_generali.Controllers
{
    /// <summary>
    /// Kontroler dokument tipova za REST API.
    /// </summary>
    [Authorize]
    public class DocumentsTypesController : ApiController
    {
        private static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        #region DocumentTypeGroupsList
        /// <summary>
        /// Vraća grupe tipova dokumenata iz OnBase-a kao JSON objekat.
        /// </summary>
        /// <returns></returns>
        [HttpGet, ActionName("DocumentTypeGroupsList")]
        [Route("api/DocumentTypes/DocumentTypeGroupsList")]
        [Authorize]
        public HttpResponseMessage DocumentTypeGroupsList()
        {
            Application application = null;

            try
            {
                _logger.Info("Povezivanje sa OnBase.");
                var connection = new Algotech.UTL.AlgotechUnityUDF.OnBaseConnection();
                application = connection.OnBaseConnect();

                if (application == null)
                {
                    _logger.Warn("OnBase konekcija nije uspostavljena.");
                    return CreateErrorResponse(
                        HttpStatusCode.ServiceUnavailable,
                        "OnBase servis trenutno nije dostupan.");
                }

                //Dictionary<string, string> docTypes = new Dictionary<string, string>();
                //foreach (DocumentTypeGroup docTypeGroup in application.Core.DocumentTypeGroups.OrderBy(d => d.Name))
                //{
                //    docTypes.Add(docTypeGroup.ID.ToString(), docTypeGroup.Name);
                //}

                var docTypes = application.Core.DocumentTypeGroups
                    .OrderBy(d => d.Name)
                    .Select(d => new
                    {
                        ID = d.ID.ToString(),
                        d.Name
                    })
                    .ToList();

                return Request.CreateResponse(
                        HttpStatusCode.OK,
                        docTypes,
                        Configuration.Formatters.JsonFormatter);

            }
            catch (Exception ex)
            {
                _logger.Error("Greška pri preuzimanju tipova dokumenata", ex);

                return CreateErrorResponse(
                    HttpStatusCode.InternalServerError,
                    "Došlo je do greške pri preuzimanju podataka o grupama tipova dokumenata.");
            }
            finally
            {
                DisconnectFromOnBase(application);
            }
        }
        #endregion

        #region DocumentTypesList
        /// <summary>
        /// Vraća tipove dokumenata iz OnBase-a kao JSON objekat, uz opcionalno filtriranje po grupi.
        /// </summary>
        /// <returns></returns>
        [HttpGet, ActionName("DocumentTypes")]
        [Route("api/DocumentTypes/DocumentTypesList")]
        [Authorize]
        public HttpResponseMessage DocumentTypesList(string documentTypeGroupName = "")
        {
            Application application = null;

            try
            {
                _logger.Info("Povezivanje sa OnBase.");
                var connection = new Algotech.UTL.AlgotechUnityUDF.OnBaseConnection();
                application = connection.OnBaseConnect();

                if (application == null)
                {
                    _logger.Warn("OnBase konekcija nije uspostavljena.");
                    return CreateErrorResponse(
                        HttpStatusCode.ServiceUnavailable,
                        "OnBase servis trenutno nije dostupan.");
                }

                var groupName = string.IsNullOrEmpty(documentTypeGroupName)
                    ? null
                    : documentTypeGroupName;

                var docTypes = application.Core.DocumentTypes
                    .Where(d => groupName == null ||
                                (d.DocumentTypeGroup != null &&
                                 d.DocumentTypeGroup.Name == groupName))
                    .OrderBy(d => d.Name)
                    .Select(d => new
                    {
                        ID = d.ID.ToString(),
                        d.Name
                    })
                    .ToList();

                return Request.CreateResponse(
                        HttpStatusCode.OK,
                        docTypes,
                        Configuration.Formatters.JsonFormatter);

            }
            catch (Exception ex)
            {
                _logger.Error("Greška pri preuzimanju tipova dokumenata", ex);

                return CreateErrorResponse(
                    HttpStatusCode.InternalServerError,
                    "Došlo je do greške pri preuzimanju podataka o tipovima dokumenata.");
            }
            finally
            {
                DisconnectFromOnBase(application);
            }
        }
        #endregion

        #region CreateErrorResponse
        private HttpResponseMessage CreateErrorResponse(
            HttpStatusCode statusCode,
            string message)
        {
            return Request.CreateResponse(
                statusCode,
                new Result
                {
                    Status = string.Empty,
                    Message = message
                });
        }
        #endregion

        #region DisconnectFromOnBase
        private static void DisconnectFromOnBase(Application application)
        {
            if (application == null)
            {
                return;
            }

            try
            {
                _logger.Info("Prekidanje OnBase konekcije.");
                var connection = new Algotech.UTL.AlgotechUnityUDF.OnBaseConnection();
                connection.OnBaseDisconnect(application);
            }
            catch (Exception ex)
            {
                // Greška pri disconnect-u ne treba da zameni već pripremljen HTTP odgovor.
                _logger.Error("Greška pri prekidanju OnBase konekcije.", ex);
            }
        }
        #endregion

        #region DocumentTypeKeywordsConfig
        /// <summary>
        /// Vraća pregled konfiguracije ključnih reči za prosleđeni tip dokumenta.
        /// </summary>
        /// <param name="documentTypeName">Naziv tipa dokumenta u OnBase sistemu.</param>
        /// <returns>JSON lista konfiguracija ključnih reči.</returns>
        [HttpGet, ActionName("DocumentTypeKeywordsConfig")]
        [Route("api/DocumentTypes/DocumentTypeKeywordsConfig")]
        public HttpResponseMessage DocumentTypeKeywordsConfig(string documentTypeName)
        {
            if (string.IsNullOrWhiteSpace(documentTypeName))
            {
                return CreateErrorResponse(
                    HttpStatusCode.BadRequest,
                    "DocumentTypeName je obavezan.");
            }

            Application application = null;

            try
            {
                _logger.Info("Povezivanje sa OnBase radi preuzimanja konfiguracije ključnih reči.");

                var connection = new Algotech.UTL.AlgotechUnityUDF.OnBaseConnection();
                application = connection.OnBaseConnect();

                if (application == null)
                {
                    _logger.Warn("OnBase konekcija nije uspostavljena.");

                    return CreateErrorResponse(
                        HttpStatusCode.ServiceUnavailable,
                        "OnBase servis trenutno nije dostupan.");
                }

                var obj = new Algotech.UTL.AlgotechUnityUDF.UnityUDF();
                var keywordConfigs = obj.GetDocumentTypeKeywordConfiguration(application, documentTypeName);

                return Request.CreateResponse(
                    HttpStatusCode.OK,
                    keywordConfigs,
                    Configuration.Formatters.JsonFormatter);
            }
            catch (Exception ex)
            {
                _logger.Error(
                    string.Format(
                        "Greška pri preuzimanju konfiguracije ključnih reči za DocumentTypeName={0}.",
                        documentTypeName),
                    ex);

                return CreateErrorResponse(
                    HttpStatusCode.InternalServerError,
                    "Došlo je do greške pri preuzimanju konfiguracije ključnih reči dokumenta.");
            }
            finally
            {
                DisconnectFromOnBase(application);
            }
        }
        #endregion

    }
}
