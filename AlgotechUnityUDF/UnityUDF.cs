// ============================================================================
// Autor:           Predrag Živić
// Datum kreiranja: 28.11.2022
// Naziv:   		Pozivanje REST servisa za digitalno potpisivanje dokumenata
//
// Opis:
// Unity Script koji se poziva iz OnBase Workflow-a preko System Task-a.
// Skripta poziva eksterni REST servis radi pokretanja procesa digitalnog
// potpisivanja dokumenata.
//
// Istorija izmena:
// 28.11.2022 - Predrag Živić - Inicijalna verzija
// 18.12.2026 - Predrag Živić - GetDocumentTypeKeywordConfiguration i GetDocumentTypeRequiredKeywords
// ============================================================================


using DataSystem.DAL.SqlHelper;
using Hyland.Unity;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;


namespace Algotech.UTL.AlgotechUnityUDF
{
    public class UnityUDF
    {
        #region Variable  
        // Logger
        private static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        #endregion

        #region DocBarcode2DocumentID
        /// <summary>
        /// Za requestID i opciono documentType vraća DocumentID
        /// </summary>
        /// <param name="application"></param>
        /// <param name="requestID"></param>
        /// <param name="documentTypeName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public long DocBarcode2DocumentID(Application application, string documentTypeName, string docBarcode)
        {
            var dateTimeStart = DateTime.Now;
            long documentID = 0;

            if (documentTypeName == string.Empty) { throw new ArgumentException("Parametar documentTypeName mora da bude prosleđen"); }
            if (docBarcode == string.Empty) { throw new ArgumentException("Parametar docBarcode mora da bude prosleđen"); }

            _logger.Debug("Početak DocBarcode2DocumentID: " + dateTimeStart);

            DocumentQuery docQuery = application.Core.CreateDocumentQuery();

            // 
            _logger.Debug("Provera RequsetID mora da bude jedinstven u okviru DocumentType");
            DocumentType documentType = application.Core.DocumentTypes.Find(documentTypeName);
            if (documentType == null)
            {
                _logger.Error(string.Format("Nije pronađen DocumentType '{0}'.", documentTypeName));
                throw new Exception(string.Format("Nije pronađen DocumentType '{0}'.", documentTypeName));
            }
            docQuery.AddDocumentType(documentType);
            docQuery.AddKeyword("DocBarcode", docBarcode, KeywordOperator.Equal, KeywordRelation.Or);

            DocumentList documents = docQuery.Execute(10);
            if (documents.Count == 0)
            {
                _logger.Error(string.Format("DocBarcode #{0} nije pronađen za DocumentType '{1}'!", docBarcode, documentTypeName));
                throw new Exception(string.Format("RequestID #{0} nije pronađen za DocumentType '{1}'!", docBarcode, documentTypeName));
            }
            if (documents.Count > 1)
            {
                _logger.Error(string.Format("DocBarcode #{0} nije jedinstven za DocumentType '{1}'!", docBarcode, documentTypeName));
                throw new Exception(string.Format("DocBarcode #{0} nije jedinstven za DocumentType '{1}'!", docBarcode, documentTypeName));
            }

            foreach (Document item in documents)
            {
                //Debug.Write(item.ID + " - " + item.Name + "\r\n");
                documentID = Convert.ToInt64(item.ID);
            }

            _logger.Debug(string.Format("Za DocBarcode #{0} DocumentID je #{1}!", docBarcode, documentID));
            // Metrika end
            var dateTimeEnd = DateTime.Now;
            var diffInSeconds = (dateTimeEnd - dateTimeStart).TotalSeconds;
            _logger.Debug("Funkcija:: DocBarcode2DocumentID finally " + dateTimeEnd + " sec " + diffInSeconds.ToString());

            return documentID;
        }
        #endregion

        #region DocBarcode2DocumentID
        /// <summary>
        /// Za docBarcode vraća DocumentID
        /// </summary>
        /// <param name="application"></param>
        /// <param name="docBarcode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public long DocBarcode2DocumentID(Application application, string docBarcode)
        {
            var dateTimeStart = DateTime.Now;
            long documentID = 0;

            if (docBarcode == string.Empty) { throw new ArgumentException("Parametar docBarcode mora da bude prosleđen"); }

            _logger.Debug("Početak DocBarcode2DocumentID: " + dateTimeStart);

            DocumentQuery docQuery = application.Core.CreateDocumentQuery();

            // Pronađi ključnu reč
            docQuery.AddKeyword("DocBarcode", docBarcode, KeywordOperator.Equal, KeywordRelation.Or);

            DocumentList documents = docQuery.Execute(10);
            if (documents.Count == 0)
            {
                _logger.Error(string.Format("DocBarcode #{0} nije pronađen!", docBarcode));
                throw new Exception(string.Format("DocBarcode #{0} nije pronađen!", docBarcode));
            }
            if (documents.Count > 1)
            {
                _logger.Error(string.Format("DocBarcode #{0} nije jedinstven'!", docBarcode));
                throw new Exception(string.Format("DocBarcode '{0}' nije jedinstven'!", docBarcode));
            }

            foreach (Document item in documents)
            {
                documentID = Convert.ToInt64(item.ID);
            }

            _logger.Debug(string.Format("Za DocBarcode #{0} DocumentID je #{1}!", docBarcode, documentID));

            // Metrika end
            var dateTimeEnd = DateTime.Now;
            var diffInSeconds = (dateTimeEnd - dateTimeStart).TotalSeconds;
            _logger.Debug("Funkcija:: DocBarcode2DocumentID finally " + dateTimeEnd + " sec " + diffInSeconds.ToString());

            return documentID;
        }
        #endregion

        #region DocumentIsExist
        /// <summary>
        /// Proverava da li dokument postoji
        /// </summary>
        /// <param name="application">OnBase Aplikacija</param>
        /// <param name="documentTypeName">OnBase dokument tip</param>
        /// <param name="docBarcode">Jedinstveni broj dokumenta</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        public bool DocumentIsExist(Application application, string documentTypeName, string docBarcode)
        {
            if (documentTypeName == string.Empty) { throw new ArgumentException("Parametar documentTypeName mora da bude prosleđen"); }
            if (docBarcode == string.Empty) { throw new ArgumentException("Parametar docBarcode mora da bude prosleđen"); }

            DocumentQuery docQuery = application.Core.CreateDocumentQuery();
            DocumentType documentType = application.Core.DocumentTypes.Find(documentTypeName);
            if (documentType == null)
            {
                throw new Exception(string.Format("Nije pronađen documentTypeName '{0}'.", documentTypeName));
            }
            docQuery.AddDocumentType(documentType);
            docQuery.AddKeyword("DocBarcode", docBarcode, KeywordOperator.Equal, KeywordRelation.Or);

            DocumentList documents = docQuery.Execute(10);
            return documents.Count != 0;
        }

        /// <summary>
        /// Za docBarcode vraća DocumentID
        /// </summary>
        /// <param name="application"></param>
        /// <param name="docBarcode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool DocumentIsExist(Application application, string docBarcode)
        {
            var dateTimeStart = DateTime.Now;
            var retValue = false;

            if (docBarcode == string.Empty) { throw new ArgumentException("Parametar docBarcode mora da bude prosleđen"); }

            _logger.Debug("Početak DocumentIsExist: " + dateTimeStart);

            DocumentQuery docQuery = application.Core.CreateDocumentQuery();

            // Pronađi ključnu reč
            docQuery.AddKeyword("DocBarcode", docBarcode, KeywordOperator.Equal, KeywordRelation.Or);

            DocumentList documents = docQuery.Execute(10);
            if (documents.Count == 0)
            {
                _logger.Error(string.Format("DocBarcode #{0} nije pronađen!", docBarcode));
                //throw new Exception(string.Format("DocBarcode #{0} nije pronađen!", docBarcode));
                retValue = false;
            }
            else
            {
                _logger.Error(string.Format("DocBarcode #{0} već postoji'!", docBarcode));
                //throw new Exception(string.Format("DocBarcode '{0}' nije jedinstven'!", docBarcode));
                retValue = true;
            }

            //long documentID = 0;
            //foreach (Document item in documents)
            //{
            //    documentID = Convert.ToInt64(item.ID);
            //    _logger.Debug("docBarcode postoji -> documentID: " + documentID);
            //}

            // Metrika end
            var dateTimeEnd = DateTime.Now;
            var diffInSeconds = (dateTimeEnd - dateTimeStart).TotalSeconds;
            _logger.Debug("Funkcija:: DocumentIsExist finally " + dateTimeEnd + " sec " + diffInSeconds.ToString());

            return retValue;
        }
        #endregion

        #region GetQueueID
        /// <summary>
        /// Vraća QueueID određenog radnog toka i naziva reda/faze
        /// </summary>
        /// <param name="application">Aplikacija sa konekcijom</param>
        /// <param name="lifeCycleName">Naziv radnog toka</param>
        /// <param name="queueName">Naziv reda u radnom toku</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public long GetQueueID(Application application, string lifeCycleName, string queueName)
        {
            var dateTimeStart = DateTime.Now;
            long queueID = 0;

            try
            {
                if (lifeCycleName == string.Empty) { throw new ArgumentException("Parametar lifeCycleName mora da bude prosleđen!"); }
                if (queueName == string.Empty) { throw new ArgumentException("Parametar queueName mora da bude prosleđen!"); }

                // Metrika
                _logger.Debug("Funkcija:: GetQueueID start " + dateTimeStart);

                // LifeCycles i pridajajući Queue
                var lifeCycle = application.Workflow.LifeCycles.Find(lifeCycleName);
                if (lifeCycle == null)
                {
                    throw new Exception(string.Format("LifeCycle '{0}' nije pronađen!", lifeCycleName));
                }
                Debug.Write(lifeCycle.ID + " - " + lifeCycle.Name);
                //.

                // Za svaki queue u radnom toku LifeCycle
                var queues = application.Workflow.Queues.ToArray();

                //string[] names = { "Steve", "Bill", "Bill Gates", "Ravi", "Mohan", "Salman", "Boski" };
                //var result = Array.Find(names, element => element == queueName); // returns "Bill"

                foreach (Hyland.Unity.Workflow.Queue queue in queues.Where(queue => queue.LifeCycle.ID == lifeCycle.ID && queue.Name == queueName))
                {
                    Debug.Write(queue.ID + " - " + queue.Name + " [" + queue.LifeCycle.Name + "]");
                    _logger.Debug(queue.ID + " - " + queue.Name + " [" + queue.LifeCycle.Name + "]");

                    if (queue.Name == queueName)
                    {
                        queueID = queue.ID;
                        _logger.Debug("Našli smo queueID= " + queueID);
                        break;
                    }
                }
                //.
            }
            catch (Exception ex)
            {
                // Logger
                _logger.Error(string.Format("Greška kod pomoćne funkcije GetQueueID koja vraća QueueID radnog toka {0} i naziva reda/faze {1}.", lifeCycleName, queueName));
                _logger.Error(ex.Message);
                _logger.Error(ex.StackTrace);
                //.
            }
            finally
            {
                // Metrika end
                var dateTimeEnd = DateTime.Now;
                var diffInSeconds = (dateTimeEnd - dateTimeStart).TotalSeconds;
                _logger.Debug("Funkcija:: GetQueueID finally " + dateTimeEnd + " sec " + diffInSeconds.ToString());
            }

            return queueID;
        }
        #endregion

        #region DocumentExport
        public string DocumentExport(Application application, long documentID)
        {
            if (documentID == 0)
                throw new ArgumentException("Morate da prosledite documentiD.");

            var uploadFolder = System.Configuration.ConfigurationManager.AppSettings["UploadFolder"];

            Document document = application.Core.GetDocumentByID(documentID);
            if (document == null)
                throw new Exception("Document was not found");

            var fileName = String.Empty;

            // Export to a file
            DefaultDataProvider defaultDataProvider = application.Core.Retrieval.Default;
            using (PageData pageData = defaultDataProvider.GetDocument(document.DefaultRenditionOfLatestRevision))
            {
                using (Stream stream = pageData.Stream)
                {
                    // Naziv datoteke
                    fileName = string.Format(uploadFolder + @"\{0}.{1}", Guid.NewGuid().ToString(), pageData.Extension);
                    Utility.WriteStreamToFile(stream, fileName);
                    var pageDataExtension = pageData.Extension;
                }
            }
            //.

            return fileName;
        }
        #endregion

        #region GetDocumentTypeID
        // Predrag Živić
        // 02.11.2023

        /// <summary>
        /// Vraća id tipa dokumenata za prosleđeni <documentTypeName>.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public long GetDocumentTypeID(Application application, string documentTypeName)
        {
            long retValue = 0;
            try
            {
                //// Idemo kroz kolekciju DocumentType i uzimamo naziv
                //foreach (DocumentType docType in _application.Core.DocumentTypes)
                //{
                //    if (docType.Name == documentTypeName)
                //    {
                //        retValue = docType.ID;
                //    }
                //}

                // Pretraga liste
                var result = application.Core.DocumentTypes.Find(x => x.Name == documentTypeName);
                retValue = result.ID;

                return retValue;
            }

            catch (SessionNotFoundException ex)
            {
                application.Diagnostics.Write(ex);
                throw new Exception("Uniti API sessija nije pronađena.", ex);
            }

            catch (UnityAPIException ex)
            {
                application.Diagnostics.Write(ex);
                throw new Exception("Dogodila se Unity API greška.", ex);
            }

            catch (Exception ex)
            {
                application.Diagnostics.Write(ex);
                throw new Exception("Nepoznata greška", ex);
            }
        }
        #endregion

        #region GetFullPath
        /// <summary>
        /// Vraća putanju datoteke
        /// </summary>
        /// <param name="diskGroupID">Disk grupa u kojoj se nalazi dokument</param>
        /// <param name="documentID">OnBase Document Handle</param>
        /// <returns></returns>
        //public string GetFullPath(long diskGroupID, long documentID)
        public string GetFullPath(long documentID)
        {
            var dateTimeStart = DateTime.Now;
            var ret = string.Empty;
            try
            {
                _logger.Debug("Metoda GetFullPath");

                var sqlHelper = new SqlHelper("connection_string_onbase");
                var sqlString = string.Empty;

                // Prva verzija
                //sqlString = string.Format("SELECT RTRIM(hsi.physicalplatter.lastuseddrive) + " +
                //    "RTRIM(hsi.itemdatapage.filepath) AS FullPath FROM hsi.itemdata " +
                //    "INNER JOIN hsi.itemdatapage ON hsi.itemdata.itemnum = hsi.itemdatapage.itemnum " +
                //    "INNER JOIN hsi.physicalplatter ON hsi.itemdatapage.logicalplatternum = hsi.physicalplatter.logicalplatternum " +
                //    "WHERE (hsi.itemdata.itemnum={0}) AND(hsi.physicalplatter.diskgroupnum={1}) AND(hsi.physicalplatter.physicalplatternum=1)", documentID, diskGroupID);

                // Sa disk grupim
                //sqlString = string.Format("SELECT TOP(1) RTRIM(hsi.physicalplatter.lastuseddrive) + " +
                //    "RTRIM(hsi.itemdatapage.filepath) AS FullPath FROM hsi.itemdata " +
                //    "INNER JOIN hsi.itemdatapage ON hsi.itemdata.itemnum = hsi.itemdatapage.itemnum " +
                //    "INNER JOIN hsi.physicalplatter ON hsi.itemdatapage.logicalplatternum = hsi.physicalplatter.logicalplatternum " +
                //    "WHERE (hsi.itemdata.itemnum={0}) AND (hsi.physicalplatter.diskgroupnum={1}) AND (hsi.physicalplatter.physicalplatternum=1) AND (hsi.itemdatapage.itempagenum=0) " +
                //    "ORDER BY hsi.itemdatapage.docrevnum DESC", documentID, diskGroupID);

                //// Bez disk grupe
                //sqlString = string.Format("SELECT TOP(1) RTRIM(hsi.physicalplatter.lastuseddrive) + " +
                //    "RTRIM(hsi.itemdatapage.filepath) AS FullPath FROM hsi.itemdata " +
                //    "INNER JOIN hsi.itemdatapage ON hsi.itemdata.itemnum = hsi.itemdatapage.itemnum " +
                //    "INNER JOIN hsi.physicalplatter ON hsi.itemdatapage.logicalplatternum = hsi.physicalplatter.logicalplatternum " +
                //    "WHERE (hsi.itemdata.itemnum={0}) AND (hsi.physicalplatter.physicalplatternum=1) AND (hsi.itemdatapage.itempagenum=0) " +
                //    "ORDER BY hsi.itemdatapage.docrevnum DESC", documentID);

                //_logger.Debug(string.Format("SQL string: {0}", sqlString));

                //ret = sqlHelper.ExecuteScalar(sqlString).ToString();

                sqlString = string.Format("SELECT TOP(1) RTRIM(hsi.physicalplatter.lastuseddrive) AS LastUsedDrive, " +
                    "RTRIM(hsi.itemdatapage.filepath) AS FilePath, " +
                    "RTRIM(hsi.physicalplatter.lastuseddrive) + " +
                    "RTRIM(hsi.itemdatapage.filepath) AS FullPath " +
                    "FROM hsi.itemdata " +
                    "INNER JOIN hsi.itemdatapage ON hsi.itemdata.itemnum = hsi.itemdatapage.itemnum " +
                    "INNER JOIN hsi.physicalplatter ON hsi.itemdatapage.logicalplatternum = hsi.physicalplatter.logicalplatternum " +
                    "WHERE (hsi.itemdata.itemnum={0}) AND (hsi.physicalplatter.physicalplatternum=1) AND (hsi.itemdatapage.itempagenum=0) " +
                    "ORDER BY hsi.itemdatapage.docrevnum DESC;", documentID);

                _logger.Debug(string.Format("SQL string: {0}", sqlString));

                var reader = sqlHelper.ExecuteReader(sqlString);
                while (reader.Read())
                {
                    ret = Convert.ToString(reader["LastUsedDrive"] + Convert.ToString(reader["FilePath"]));
                }
                reader.Close();
                return ret;
            }
            catch (Exception ex)
            {
                // Logger
                _logger.Error(string.Format("Greška kod preuzimaja podataka o putanji datoteke documentID.", documentID));
                _logger.Error(ex.Message);
                _logger.Error(ex.StackTrace);
                //.

                throw new Exception(ex.Message);
            }
            finally
            {
                // Metrika end
                var dateTimeEnd = DateTime.Now;
                var diffInSeconds = (dateTimeEnd - dateTimeStart).TotalSeconds;
                _logger.Debug("Funkcija:: GetFullPath finally " + dateTimeEnd + " sec " + diffInSeconds.ToString());
            }
            return ret;

        }
        #endregion

        #region IsValidGroupType
        /// <summary>
        /// Vraća putanju datoteke
        /// </summary>
        /// <param name="documentTypeName">OnBase documentTypeName </param>
        /// <param name="groupType">Keyword groupType</param>
        /// <returns></returns>
        public bool IsValidGroupType(string documentTypeName, string groupType)
        {
            var dateTimeStart = DateTime.Now;
            var ret = false;
            try
            {
                _logger.Debug("Funkcija:: IsValidGroupType");

                var sqlHelper = new SqlHelper("connection_string_mssql");
                var sqlString = string.Empty;

                sqlString = string.Format("SELECT COUNT(*) FROM GroupType_Doctype WHERE DocumentTypeName='{0}' AND GroupType='{1}'", documentTypeName, groupType);

                _logger.Debug(string.Format("SQL string: {0}", sqlString));

                // Ako postoji u data setu onda je kombinacija dobra
                ret = Convert.ToBoolean(sqlHelper.ExecuteScalar(sqlString));
            }
            catch (Exception ex)
            {
                // Logger
                _logger.Error(string.Format("Greška kod provere podataka DocumentTypeName '{0}' GroupType '{1}'.", documentTypeName, groupType));
                _logger.Error(ex.Message);
                _logger.Error(ex.StackTrace);
                //.

                throw new Exception(ex.Message);
            }
            finally
            {
                // Metrika end
                var dateTimeEnd = DateTime.Now;
                var diffInSeconds = (dateTimeEnd - dateTimeStart).TotalSeconds;
                _logger.Debug("Funkcija:: IsValidGroupType finally " + dateTimeEnd + " sec " + diffInSeconds.ToString());
            }
            return ret;

        }
        #endregion

        #region GetKeywordDataType
        /// <summary>
        /// Vraća ID tipa podatka (DataType) ključne reči.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static KeywordDataType GetKeywordDataType(Application application, string keywordTypeName)
        {
            try
            {
                _logger.Debug("Funckija GetKeywordDataType");
                _logger.Debug(string.Format("keywordTypeName: {0}.", keywordTypeName));

                KeywordDataType keywordTypeDataType = KeywordDataType.Undefined;
                foreach (KeywordType keywordType in application.Core.KeywordTypes)
                {
                    if (keywordType.Name == keywordTypeName)
                    {
                        keywordTypeDataType = keywordType.DataType;
                    }
                }

                return keywordTypeDataType;
            }

            catch (Exception ex)
            {
                // Logger
                _logger.Error("Nepoznata greška");
                _logger.Error(ex.Message);
                _logger.Error(ex.StackTrace);
                //.

                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region GetFilesFullPath
        /// <summary>
        /// Vraća putanju datoteke
        /// </summary>
        /// <param name="diskGroupID">Disk grupa u kojoj se nalazi dokument</param>
        /// <param name="documentID">OnBase Document Handle</param>
        /// <returns></returns>
        public Dictionary<string, string> GetFilesFullPath(long diskGroupID, long documentID)
        {
            var dateTimeStart = DateTime.Now;

            try
            {
                _logger.Debug("Metoda GetFullPath");

                var sqlHelper = new SqlHelper("connection_string_onbase");
                var sqlString = string.Empty;

                var lastRevisionNum = GetLastRevisionNum(diskGroupID, documentID);

                // Sve datoteke određenog dokumenta poslednje revizije sortirano po broju revizije
                sqlString = string.Format("SELECT hsi.itemdatapage.itempagenum AS PageNum, RTRIM(hsi.physicalplatter.lastuseddrive) + RTRIM(hsi.itemdatapage.filepath) AS FullPath FROM hsi.itemdata " +
                    "INNER JOIN hsi.itemdatapage ON hsi.itemdata.itemnum = hsi.itemdatapage.itemnum " +
                    "INNER JOIN hsi.physicalplatter ON hsi.itemdatapage.logicalplatternum = hsi.physicalplatter.logicalplatternum " +
                    "WHERE (hsi.itemdata.itemnum = {0}) AND " +
                    "(hsi.physicalplatter.diskgroupnum = {1}) AND " +
                    "(hsi.physicalplatter.physicalplatternum=1) AND " +
                    "(hsi.itemdatapage.docrevnum={2})" +
                    "ORDER BY hsi.itemdatapage.itempagenum", documentID, diskGroupID, lastRevisionNum);

                _logger.Debug(string.Format("SQL string: {0}", sqlString));

                var reader = sqlHelper.ExecuteReader(sqlString);

                string pageNum;
                string filePath;
                var list = new Dictionary<string, string>();
                while (reader.Read())
                {
                    pageNum = Convert.ToString(reader["PageNum"]);
                    filePath = Convert.ToString(reader["FullPath"]);
                    list.Add(pageNum, filePath);
                }
                reader.Close();

                return list;
            }
            catch (Exception ex)
            {
                // Logger
                _logger.Error(string.Format("Greška kod preuzimaja podataka o putanji datoteke documentID.", documentID));
                _logger.Error(ex.Message);
                _logger.Error(ex.StackTrace);
                //.

                throw new Exception(ex.Message);
            }
            finally
            {
                // Metrika end
                var dateTimeEnd = DateTime.Now;
                var diffInSeconds = (dateTimeEnd - dateTimeStart).TotalSeconds;

                _logger.Debug("Funkcija:: GetFullPath finally " + dateTimeEnd + " sec " + diffInSeconds.ToString());
            }

        }
        #endregion

        #region GetLastRevisionNum
        /// <summary>
        /// Vraća broj poslednje revizije dokumenta
        /// </summary>
        /// <param name="diskGroupID">Disk grupa u kojoj se nalazi dokument</param>
        /// <param name="documentID">OnBase Document Handle</param>
        /// <returns></returns>
        public short GetLastRevisionNum(long diskGroupID, long documentID)
        {
            var dateTimeStart = DateTime.Now;
            short ret = 0;
            try
            {
                _logger.Debug("Metoda GetLastRevisionNum");

                var sqlHelper = new SqlHelper("connection_string_onbase");
                var sqlString = string.Empty;

                sqlString = string.Format("SELECT MAX(hsi.itemdatapage.docrevnum) AS LastVersion FROM hsi.itemdata " +
                    "INNER JOIN hsi.itemdatapage ON hsi.itemdata.itemnum = hsi.itemdatapage.itemnum " +
                    "INNER JOIN hsi.physicalplatter ON hsi.itemdatapage.logicalplatternum = hsi.physicalplatter.logicalplatternum " +
                    "WHERE (hsi.itemdata.itemnum = {0}) AND (hsi.physicalplatter.diskgroupnum = {1}) AND (hsi.physicalplatter.physicalplatternum = 1)", documentID, diskGroupID);

                _logger.Debug(string.Format("SQL string: {0}", sqlString));

                ret = Convert.ToInt16(sqlHelper.ExecuteScalar(sqlString));
            }
            catch (Exception ex)
            {
                // Logger
                _logger.Error(string.Format("Greška kod preuzimaja podataka o poslednjoj verziji datoteke.", documentID));
                _logger.Error(ex.Message);
                _logger.Error(ex.StackTrace);
                //.

                throw new Exception(ex.Message);
            }
            finally
            {
                // Metrika end
                var dateTimeEnd = DateTime.Now;
                var diffInSeconds = (dateTimeEnd - dateTimeStart).TotalSeconds;
                _logger.Debug("Funkcija:: GetFullPath finally " + dateTimeEnd + " sec " + diffInSeconds.ToString());
            }
            return ret;

        }
        #endregion

        #region GetSequenceValue
        /// <summary>
        /// Vraća vrednost sekvencer
        /// </summary>
        /// <param name="prefix">Prefix</param>
        /// <returns></returns>
        public long GetSequenceValue(string prefix)
        {
            var dateTimeStart = DateTime.Now;

            try
            {
                _logger.Debug("Metoda GetSequenceValue");
                _logger.Debug("Konektujem Sql");

                var sqlHelper = new SqlHelper("connection_string_mssql");

                // Napravi sql string
                var sqlString = string.Format(@"SELECT NEXT VALUE FOR RefNo_{0} AS seq", prefix);

                _logger.Debug(string.Format("SQL string: {0}", sqlString));

                // Pukni upit
                var reader = sqlHelper.ExecuteReader(sqlString);
                long seq = 0;
                if (reader.Read())
                {
                    seq = Convert.ToInt64(reader["seq"]);
                }
                reader.Close();
                reader.Dispose();
                //.

                //return string.Format("{0}-{1}/{2}", prefix, seq, DateTime.Now.Year);
                return seq;
            }
            catch (Exception ex)
            {
                // Logger
                _logger.Error(string.Format("Greška kod preuzimaja podataka o sekvenci za [{0}].", prefix));
                _logger.Error(ex.Message);
                _logger.Error(ex.StackTrace);
                //.

                throw new Exception(ex.Message);
            }
            finally
            {
                // Metrika end
                var dateTimeEnd = DateTime.Now;
                var diffInSeconds = (dateTimeEnd - dateTimeStart).TotalSeconds;

                _logger.Debug("Funkcija:: GetFullPath finally " + dateTimeEnd + " sec " + diffInSeconds.ToString());
            }

        }
        #endregion

        #region RemoveKeywordRecord
        public bool RemoveKeywordRecord(Application app, Document document, string keywordTypeName)
        {
            var dateTimeStart = DateTime.Now;

            try
            {
                _logger.Debug("Funkcija:: RemoveKeywordRecord");
                //_logger.Debug("Pokušaj ažuriranja zapisa ključnih reči...");

                // Keyword tip
                KeywordType keywordType = app.Core.KeywordTypes.Find(keywordTypeName);
                if (keywordType == null)
                {
                    return false;
                    throw new Exception("Tip ključne reči nije pronađen");
                }
                // Idemo da uklonimo ključnu reč
                var forceLockDocument = System.Configuration.ConfigurationManager.AppSettings["ForceLockDocumentOnDelete"] == "True";
                if (forceLockDocument == true)
                {
                    _logger.Debug(string.Format("Zaključavanje dokumenta : {0}.", document.ID));
                    using (DocumentLock documentLock = document.LockDocument())
                    {
                        if (documentLock.Status != DocumentLockStatus.LockObtained)
                        {

                            _logger.Warn(string.Format("Zaključavanje dokumenta DocumentID: {0} nije uspelo!", document.ID));
                            throw new Exception("Failed to lock document");
                        }
                    }
                }
                //.

                _logger.Debug("Pokušaj CreateKeywordModifier...");
                KeywordModifier keywordModifier = document.CreateKeywordModifier();

                // Pronalazimo zapis u dokumentu
                _logger.Debug("Pokušaj da se pronađe zapis...");
                KeywordRecord keywordRecord = document.KeywordRecords.Find(keywordType);
                if (keywordRecord == null)
                {
                    //return false;
                    //throw new Exception("Zapis ključne reči nije pronađen");
                    _logger.Debug("Zapis ključne reči nije pronađen");
                }
                else
                {
                    // Find the old keyword from the record of the keyword type.
                    _logger.Debug("Pronađite staru ključnu reč iz zapisa tipa ključne reči i uradi RemoveKeyword...");
                    var keyword = keywordRecord.Keywords.Find(keywordTypeName);
                    keywordModifier.RemoveKeyword(keyword);
                }

                keywordModifier.ApplyChanges();
                //.

                _logger.Debug("Ključna reč je uklonjena.");
                return true;
            }

            catch (Exception ex)
            {
                // Logger
                _logger.Error(string.Format("Greška kod uklanjanja ključne reči documentID {0} keywordTypeName {1}.", document.ID, keywordTypeName));
                _logger.Error(ex.Message);
                _logger.Error(ex.StackTrace);
                //.

                throw new Exception(ex.Message);
            }
            finally
            {
                // Metrika end
                var dateTimeEnd = DateTime.Now;
                var diffInSeconds = (dateTimeEnd - dateTimeStart).TotalSeconds;

                _logger.Debug("Funkcija:: RemoveKeywordRecord finally " + dateTimeEnd + " sec " + diffInSeconds.ToString());
            }
        }
        #endregion

        #region GetModul97
        /// <summary>
        /// Računaj broj po modulu 97 
        /// </summary>
        /// <param name="strBroj"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        // 
        public static string GetModul97(string strBroj)
        {
            // Inicijalizacija promenljivih
            string kontrolniBroj = "";
            int i;

            // Dodavanje dve nule    
            strBroj += "00";

            // Kontrola ispravnosti unesenog poziva na broj       
            foreach (char cifra in strBroj)
            {
                if ("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ -".IndexOf(cifra) == -1)
                {
                    throw new Exception("Neispravan unos. Dozvoljeno je unositi samo brojeve, velika slova engleskog alfabeta, razmak i znak '-'.");
                }
            }

            if (strBroj != "00")
            {
                // Konverzija slova u brojeve
                strBroj = strBroj.Replace("A", "10");
                strBroj = strBroj.Replace("B", "11");
                strBroj = strBroj.Replace("C", "12");
                strBroj = strBroj.Replace("D", "13");
                strBroj = strBroj.Replace("E", "14");
                strBroj = strBroj.Replace("F", "15");
                strBroj = strBroj.Replace("G", "16");
                strBroj = strBroj.Replace("H", "17");
                strBroj = strBroj.Replace("I", "18");
                strBroj = strBroj.Replace("J", "19");
                strBroj = strBroj.Replace("K", "20");
                strBroj = strBroj.Replace("L", "21");
                strBroj = strBroj.Replace("M", "22");
                strBroj = strBroj.Replace("N", "23");
                strBroj = strBroj.Replace("O", "24");
                strBroj = strBroj.Replace("P", "25");
                strBroj = strBroj.Replace("Q", "26");
                strBroj = strBroj.Replace("R", "27");
                strBroj = strBroj.Replace("S", "28");
                strBroj = strBroj.Replace("T", "29");
                strBroj = strBroj.Replace("U", "30");
                strBroj = strBroj.Replace("V", "31");
                strBroj = strBroj.Replace("W", "32");
                strBroj = strBroj.Replace("X", "33");
                strBroj = strBroj.Replace("Y", "34");
                strBroj = strBroj.Replace("Z", "35");

                // Uklanjanje ne-alfanumerickih karaktera
                for (i = 0; i < strBroj.Length; i++)
                {
                    if (!char.IsNumber(strBroj[i]))
                    {
                        strBroj = strBroj.Remove(i, 1).Insert(i, " ");
                    }
                }

                strBroj = strBroj.Replace(" ", "");
                strBroj = strBroj.Replace("-", "");

                // Izracunavanje kontrolnog broja            
                kontrolniBroj = (98 - (decimal.Parse(strBroj) - Math.Floor(decimal.Parse(strBroj) / 97) * 97)).ToString("00");
            }

            return kontrolniBroj;
        }
        #endregion

        #region GetDocumentTypeKeywordConfiguration
        /// <summary>
        /// Vraća konfiguraciju ključnih reči za dati tip dokumenta u OnBase sistemu.
        /// Važna napomena: Hyland eksplicitno upozorava da konfiguracija obaveznih ključnih reči sama po sebi ne garantuje validaciju prilikom direktnog slanja podataka sistemu. Zato bih u metodi DocumentImport implementirao i dinamičku validaciju obaveznih ključnih reči na osnovu konfiguracije koju sada uspešno čitaš.
        /// </summary>
        /// <param name="application">Aktivna OnBase konekcija.</param>
        /// <param name="documentTypeName">Naziv tipa dokumenta.</param>
        /// <returns>Lista konfiguracija ključnih reči.</returns>
        public List<object> GetDocumentTypeKeywordConfiguration(
            Application application, string documentTypeName)
        {
            if (string.IsNullOrWhiteSpace(documentTypeName))
            {
                throw new ArgumentException(
                    "Parametar documentTypeName mora da bude prosleđen.");
            }

            DocumentType documentType =
                application.Core.DocumentTypes.Find(documentTypeName);

            if (documentType == null)
            {
                throw new Exception(string.Format(
                    "Nije pronađen tip dokumenta '{0}'.", documentTypeName));
            }

            var keywordConfigurations = new List<object>();

            KeywordTypeList ktListUniqueness =
                documentType.KeywordTypesUsedForNewDocumentUniqueness;

            KeywordTypeList ktRequiredForArchivals =
                documentType.KeywordTypesRequiredForArchival;

            KeywordTypeList ktRequiredForRetrievals =
                documentType.KeywordTypesRequiredForRetrieval;

            KeywordTypeList ktReadOnlyKeywordTypes =
                documentType.ReadOnlyKeywordTypes;

            var processedKeywordIDs = new HashSet<long>();

            //// DefaultProperties 
            //var defaultProperties = new[] 
            //{    
            //    typeof(DocumentType),     
            //    typeof(KeywordRecordType),    
            //    typeof(KeywordType)
            //}
            //.SelectMany(t => t.GetMembers()
            //    .Where(m => m.Name.IndexOf(
            //        "Default", StringComparison.OrdinalIgnoreCase) >= 0)
            //    .Select(m => new
            //    {
            //        ClassName = t.Name,
            //        MemberName = m.Name,
            //        MemberType = m.MemberType.ToString(),
            //        Definition = m.ToString()
            //    }))
            //.ToList();
            ////..

            foreach (KeywordRecordType keywordRecordType in documentType.KeywordRecordTypes)
            {
                foreach (KeywordType keywordType in keywordRecordType.KeywordTypes)
                {
                    // Sprečavanje dupliranja ključnih reči
                    if (!processedKeywordIDs.Add(keywordType.ID))
                    {
                        continue;
                    }

                    // Preuzimanje podrazumevane vrednosti ključne reči
                    Keyword defaultKeyword =
                        keywordType.CreateKeywordWithDefaultValue(documentType);

                    string defaultValue =
                        defaultKeyword != null && !defaultKeyword.IsBlank
                            ? defaultKeyword.Value.ToString()
                            : null;

                    keywordConfigurations.Add(new
                    {
                        KeywordID = keywordType.ID,
                        KeywordName = keywordType.Name,
                        DataType = keywordType.DataType.ToString(),

                        HasDefaultValue = !string.IsNullOrWhiteSpace(defaultValue),
                        DefaultValue = defaultValue,

                        IsUniqueness = ktListUniqueness
                            .Any(x => x.ID == keywordType.ID),

                        IsRequiredForImport = ktRequiredForArchivals
                            .Any(x => x.ID == keywordType.ID),

                        IsRequiredForRetrieval = ktRequiredForRetrievals
                            .Any(x => x.ID == keywordType.ID),

                        IsReadOnly = ktReadOnlyKeywordTypes
                            .Any(x => x.ID == keywordType.ID)
                    });
                }
            }

            return keywordConfigurations;
        }
        #endregion

        #region GetDocumentTypeRequiredKeywords
        /// <summary>
        /// Vraća ključne reči koje su obavezne prilikom importa
        /// dokumenta za zadati tip dokumenta u OnBase sistemu.
        /// </summary>
        /// <param name="application">Aktivna OnBase konekcija.</param>
        /// <param name="documentTypeName">Naziv tipa dokumenta.</param>
        /// <returns>Lista obaveznih tipova ključnih reči.</returns>
        public KeywordTypeList GetDocumentTypeRequiredKeywords(
            Application application, string documentTypeName)
        {
            if (string.IsNullOrWhiteSpace(documentTypeName))
            {
                throw new ArgumentException(
                    "Parametar documentTypeName mora da bude prosleđen.");
            }

            DocumentType documentType =
                application.Core.DocumentTypes.Find(documentTypeName);

            if (documentType == null)
            {
                throw new ArgumentException(string.Format(
                    "Nije pronađen tip dokumenta '{0}'.", documentTypeName));
            }

            return documentType.KeywordTypesRequiredForArchival;
        }
        #endregion
    }
}
