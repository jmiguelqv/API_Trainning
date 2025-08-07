using System;
using System.Collections.Generic;
using Hyland.Unity.Extensions;
using Hyland.Unity;
using Hyland.Unity.UnityForm;
using System.IO;

namespace UnityAPI
{
    public class Archival
    {
        private Hyland.Unity.Application app = null;

        public long StoreNewLoanDocument(Hyland.Unity.Application app, MemoryStream file, string ext, long VendorID, long PONumber, List<Keyword> POLine1Info, List<Keyword> Signer2Info)
        {
            //Vendor ID, PO Number, PO Amount, PO Date, AP - PO Line Items // PO LineNumber, Item Number,Description, Quantity, Unity Price//
            try
            {
                long newDocID = -1;
                // Create the PageData from the file path. (Use a using statement).
                using (PageData pageData = app.Core.Storage.CreatePageData(file,ext))
                {
                    // Find the DocumentType for "AP - Purchase Order". Check for null.
                    DocumentType documentType = app.Core.DocumentTypes.Find("AP - Purchase Order");
                    if (documentType == null)
                    {
                        throw new Exception("Could not find document type: AP - Purchase Order");
                    }
                    // Find the FileType for "Image File format". Check for null.
                    FileType imageFileType = app.Core.FileTypes.Find("Image File Format"); //or search for 2
                    if (imageFileType == null)
                    {
                        throw new Exception("Could not find file format: Image File Format");
                    }
                    // Create the StoreNewDocumentProperties object.
                    StoreNewDocumentProperties newDocProps = app.Core.Storage.CreateStoreNewDocumentProperties(documentType, imageFileType);
                    // Find the keyword type for "Vendor ID". Check for null.
                    KeywordType vendorIDNumKeyType = app.Core.KeywordTypes.Find("Vendor ID");
                    if (vendorIDNumKeyType == null)
                    {
                        throw new Exception("Could not find keyword type: Vendor ID");
                    }
                    // Create a keyword of this type. Use the TryCreateKeyword extension method. The VendorID is passed into the method.
                    Keyword VendorIDKeyword = null;
                    if (!vendorIDNumKeyType.TryCreateKeyword(VendorID, out VendorIDKeyword))
                    {
                        throw new Exception("Vendor ID keyword could not be created.");
                    }
                    // Add the new keyword to our properties.
                    newDocProps.AddKeyword(VendorIDKeyword);
                    // Find the keyword type for "PO Number". Check for null.
                    KeywordType POnumberKeyType = app.Core.KeywordTypes.Find("PO Number");
                    if (POnumberKeyType == null)
                    {
                        throw new Exception("Could not find keyword type: PO Number");
                    }
                    // Create a keyword of this type. Use the TryCreateKeyword extension method. The PO Number is passed into the method.
                    Keyword POnumberKeyword = null;
                    if (!POnumberKeyType.TryCreateKeyword(PONumber, out POnumberKeyword))
                    {
                        throw new Exception("PO Number  keyword could not be created.");
                    }
                    // Add the new keyword to our properties.
                    newDocProps.AddKeyword(POnumberKeyword);
                    // Find keyword record type for "AP - PO Line Items" Check for null.
                    KeywordRecordType keyRecType = app.Core.KeywordRecordTypes.Find("AP - PO Line Items");
                    if (keyRecType == null)
                    {
                        throw new Exception("Keyword Record type not found.");
                    }
                    // Create editable keyword record 1 from keyword record type.
                    EditableKeywordRecord ekr1 = keyRecType.CreateEditableKeywordRecord();
                    // foreach keyword in POLine1Info keyword list, add the keyword to the editable keyword record
                    foreach (Keyword key in POLine1Info)
                    {
                        ekr1.AddKeyword(key);
                    }
                    // Add the editable keyword record 1 to the new document properties. 
                    newDocProps.AddKeywordRecord(ekr1);
                    // Create editable keyword record 2 from keyword record type.
                    EditableKeywordRecord ekr2 = keyRecType.CreateEditableKeywordRecord();
                    // foreach keyword in Signer2Info keyword list, add the keyword to the editable keyword record
                    foreach (Keyword key in Signer2Info)
                    {
                        ekr2.AddKeyword(key);
                    }
                    // Add the editable keyword record 2 to the new document properties. 
                    newDocProps.AddKeywordRecord(ekr2);
                    // Create the new document.
                    Document newDocument = app.Core.Storage.StoreNewDocument(pageData, newDocProps);
                    // Set the newDocID to the ID of the newly imported document. 
                    newDocID = newDocument.ID;

                    return newDocID;
                }
            }

            catch (SessionNotFoundException ex)
            {
                app.Diagnostics.Write(ex);
                throw new Exception("The Unity API session could not be found, please reconnect.", ex);
            }
            catch (UnityAPIException ex)
            {
                app.Diagnostics.Write(ex);
                throw new Exception("There was a Unity API exception.", ex);
            }
            catch (Exception ex)
            {
                app.Diagnostics.Write(ex);
                throw new Exception("There was an unknown exception.", ex);
            }
        }


        public long StoreNewUserUnityForm(string FullName, string ManagerName)
        {
            long newDocID = -1;
            try
            {
                // Find the Unity form Template for "New User Request Form". Check for null.
                FormTemplate newUserTemplate = app.Core.UnityFormTemplates.Find("New User Request Form");
                if (newUserTemplate == null)
                {
                    throw new Exception("Could not find the unity template with name: New User Request Form");
                }
                // Create the StoreNewUnityFormProperties object.
                StoreNewUnityFormProperties unityFormProps = app.Core.Storage.CreateStoreNewUnityFormProperties(newUserTemplate);
                // Find the KeywordType for "Full Name". Check for null.
                KeywordType fullNameKeywordType = app.Core.KeywordTypes.Find("Full Name");

                if (fullNameKeywordType == null)
                {
                    throw new Exception("Could not find the keyword type with name: Full Name");
                }
                // Create a keyword for this type. Use the TryCreateKeyword extension method. The FullName value is passed into this method.
                Keyword fullNameKeyword = null;
                if (!fullNameKeywordType.TryCreateKeyword(FullName, out fullNameKeyword))
                {
                    throw new Exception("Could not create the full name keyword.");
                }
                // Add the full name keyword to our properties.
                unityFormProps.AddKeyword(fullNameKeyword);
                // Find the KeywordType for "Manager Name". Check for null.
                KeywordType managerNameKeyType = app.Core.KeywordTypes.Find("Manager Name");
                if (managerNameKeyType == null)
                {
                    throw new Exception("Could not find the keyword type with name: Manager Name");
                }
                // Create a keyword for this type. Use the TryCreateKeyword extension method. The ManagerName value is passed into this method.
                Keyword managerNameKey = null;
                if (!managerNameKeyType.TryCreateKeyword(ManagerName, out managerNameKey))
                {
                    throw new Exception("Could not create the manager name keyword.");
                }
                // Add the manager name keyword to our properties. 
                unityFormProps.AddKeyword(managerNameKey);
                // Archive the Unity Form.
                Document newUnityFormDocument = app.Core.Storage.StoreNewUnityForm(unityFormProps);
                // Set the newDocID. 
                newDocID = newUnityFormDocument.ID;
            }
            catch (SessionNotFoundException ex)
            {
                app.Diagnostics.Write(ex);
                throw new Exception("The Unity API session could not be found, please reconnect.", ex);
            }
            catch (UnityAPIException ex)
            {
                app.Diagnostics.Write(ex);
                throw new Exception("There was a Unity API exception.", ex);
            }
            catch (Exception ex)
            {
                app.Diagnostics.Write(ex);
                throw new Exception("There was an unknown exception.", ex);
            }
            return newDocID;
        }

        //public Archival(Hyland.Unity.Application app)
        //{
        //    if (app == null)
        //    {
        //        throw new ArgumentNullException("app", "The Unity application object is null, make sure to connect first.");
        //    }
        //    this.app = app;
        //}
    }
}
