using System;
using System.Runtime.Serialization;
using Asi;
using Asi.Atom;
using Asi.Business.ContentManagement;
using Asi.Business.ContentManagement.ContentType;
using System.Diagnostics.CodeAnalysis;

namespace GovPay
{
    /// <summary>
    /// Implements base logic for the GovPay iPart.
    /// </summary>
    [DataContract(Name = "GovPay")]
    public class GovPayCommon : iPartCommonBase
    {
        //private readonly bool mIsNew;
        private bool? mPromptUnauthenticatedUsers;
        private string orderConfirmationUrl;
        //private string cartHomeUrl;
        public const string PurposeCart = "Cart";
        public const string PurposeNonCart = "Donation";

        #region Constructors

        /// <summary>
        /// Creates a new GovPayCommon object.
        /// </summary>
        public GovPayCommon()
        {
            this.mPromptUnauthenticatedUsers = true;
            OrgArkConnectionData = string.Empty;
        }

        /// <summary>
        /// Creates a new GovPayCommon object.
        /// </summary>
        /// <param name="contentKey"></param>
        public GovPayCommon(Guid contentKey) : base(contentKey) 
        {
            //this.orderConfirmationUrl = string.Empty;
            //this.cartHomeUrl = string.Empty;
            //this.mIsNew = true;
            this.mPromptUnauthenticatedUsers = true;
        }

        #endregion

        #region Properties

        [ExcludeFromCodeCoverage, DataMember(Name = "CommitSequence")]
        public int CommitSequence 
        { 
            get; 
            set; 
        }
        [DataMember(Name = "OrgArkConnectionData")]
        public string OrgArkConnectionData
        {
            get;
            set;
        }
        public override Guid ContentTypeKey
        {
            get
            {
                // TODO: Define your Content Type in iMIS (Content Manager->Maintenance->Content types)
                // TODO: Once the Content Type is defined, copy and paste its ContentKey value here.
                // remove below comments for testing locally
                //test
                //return new Guid("40266085-d15d-4d7a-a81f-ffe969527c63");
                //prod         
                return new Guid("f8b0b06f-3eb7-424b-b0ec-0267b89323ce");
                
            }
        }

        private string DefaultOrderConfirmationUrl
        {
            get
            {
                Content fromContentCode = Content.GetFromContentCode("OrderConfirmation", base.BusinessContainer);
                return ((fromContentCode != null) ? fromContentCode.DocumentPath : string.Empty);
            }
        }

        //private string DefaultCartHomeUrl
        //{
        //    get
        //    {
        //        Content fromContentCode = Content.GetFromContentCode("Cart_Home", base.BusinessContainer);
        //        return ((fromContentCode != null) ? fromContentCode.DocumentPath : string.Empty);
        //    }
        //}

        //[ExcludeFromCodeCoverage, DataMember(Name = "DoNotRenderInDesignMode")]
        //public bool DoNotRenderInDesignMode
        //{
        //    get;
        //    set;
        //}

        //[ExcludeFromCodeCoverage]
        //public override bool IsNew
        //{
        //    get
        //    {
        //        return this.mIsNew;
        //    }
        //}

        [DataMember(Name="OrderConfirmationUrl")]
        public string OrderConfirmationUrl
        {
            get
            {
                if (string.IsNullOrEmpty(this.orderConfirmationUrl))
                {
                    this.orderConfirmationUrl = this.DefaultOrderConfirmationUrl;
                }
                return this.orderConfirmationUrl;
            }
            set
            {
                this.orderConfirmationUrl = value;
            }
        }

        //[DataMember(Name = "CartHomeUrl")]
        //public string CartHomeUrl
        //{
        //    get
        //    {
        //        if (string.IsNullOrEmpty(this.CartHomeUrl))
        //        {
        //            this.orderConfirmationUrl = this.CartHomeUrl;
        //        }
        //        return this.CartHomeUrl;
        //    }
        //    set
        //    {
        //        this.CartHomeUrl = value;
        //    }
        //}

        [DataMember(Name="OrderPurpose"), ExcludeFromCodeCoverage]
        public string OrderPurpose { get; set; }

        private static StringPair[] OrderPurposes
        {
            get
            {
                return new StringPair[] { new StringPair("Cart", ResourceManager.GetWord("Cart")), new StringPair("Donation", ResourceManager.GetWord("Donation")) };
            }
        }

        [DataMember(Name="PageTitle"), ExcludeFromCodeCoverage]
        public string PageTitle 
        { 
            get; 
            set; 
        }

        [DataMember(Name="PromptUnauthenticatedUsers")]
        public bool PromptUnauthenticatedUsers
        {
            get
            {
                bool? mPromptUnauthenticatedUsers = this.mPromptUnauthenticatedUsers;
                return (mPromptUnauthenticatedUsers.HasValue ? mPromptUnauthenticatedUsers.GetValueOrDefault() : true);
            }
            set
            {
                this.mPromptUnauthenticatedUsers = new bool?(value);
            }
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// Configure and set display for CONFIGURATION PAGE
        /// </summary>
        /// <param name="ap"></param>
        public override void ConfigureAtomProperty(Asi.Atom.AtomProperty ap)
        {
            base.ConfigureAtomProperty(ap);

            switch (ap.Name)
            {
                // TODO: Remove this 'case' and add a 'case' for each of your configuration properties.
                //case "ExampleShowUserId":
                //    ap.Caption = ResourceManager.GetPhrase("Asi.Web.iParts.ExampleShowUserId",
                //        "Enable display of the current user ID.");
                //    break;
                //case "ShowOrderId":
                //    ap.Caption = ResourceManager.GetPhrase("OrderId",
                //        "Enable display of the OrderID.");
                //    break;
                //default:
                //    break;
                case "PageTitle":
                    ap.Caption = ResourceManager.GetPhrase("Asi.Web.iParts.PageTitle", "Title");
                    break;

                case "DoNotRenderInDesignMode":
                    ap.Caption = ResourceManager.GetPhrase("Asi.Web.iParts.DoNotRenderInDesignMode", "Do not render in design mode");
                    break;

                case "ShowBorder":
                    ap.Caption = ResourceManager.GetPhrase("Asi.Web.iParts.ShowBorder", "Display a border around this content");
                    break;

                case "PromptUnauthenticatedUsers":
                    ap.Caption = ResourceManager.GetPhrase("Asi.Web.iParts.PromptUnauthenticatedUsers", "Prompt unauthenticated users to sign in");
                    ap.HIControlType = AtomHIControlType.CheckBoxSet;
                    break;

                case "OrderConfirmationUrl":
                    ap.Caption = ResourceManager.GetPhrase("Asi.Web.iParts.Commerce.OrderConfirmationUrl", "URL for order confirmation");
                    ap.HIControlRepeatColumns = 60;
                    ap.HIControlWidth = 60;
                    ap.MaxLength = 0xff;
                    ap.Required = true;
                    ap.HIControlType = AtomHIControlType.DocumentPathSelector;
                    ap.StartingPathDocumentVersionKey = new Guid("925EF7AE-CAE2-41C3-BB4D-B13C17EBD928");
                    break;
                
                //case "CartHomeUrl":
                //    ap.Caption = ResourceManager.GetPhrase("Asi.Web.iParts.Commerce.CartHomeUrl", "URL for Cart");
                //    ap.HIControlRepeatColumns = 60;
                //    ap.HIControlWidth = 60;
                //    ap.MaxLength = 0xff;
                //    ap.Required = true;
                //    ap.HIControlType = AtomHIControlType.DocumentPathSelector;
                //    ap.StartingPathDocumentVersionKey = new Guid("925EF7AE-CAE2-41C3-BB4D-B13C17EBD928");
                //    break;

                case "OrderPurpose":
                    ap.Caption = ResourceManager.GetPhrase("Asi.Web.iParts.Commerce.SubmitOrderButtonLink.OrderPurpose", "Purpose");
                    ap.HIControlType = AtomHIControlType.DropDownList;
                    ap.ValueList = OrderPurposes;
                    break;

                case "CommitSequence":
                    ap.Caption = ResourceManager.GetPhrase("Asi.Web.iParts.CommitSequence", "Commit sequence");
                    break;

            }
        }
        public override ContentParameterCollection GetCurrentParameterValues()
            {
                ContentParameterCollection currentParameterValues = base.GetCurrentParameterValues();
                //currentParameterValues.Add("PageTitle", this.PageTitle ?? string.Empty);
                //currentParameterValues.Add("DoNotRenderInDesignMode", this.DoNotRenderInDesignMode);
                //currentParameterValues.Add("ShowBorder", this.ShowBorder);
                currentParameterValues.Add("PromptUnauthenticatedUsers", this.PromptUnauthenticatedUsers);
                currentParameterValues.Add("OrderConfirmationUrl", this.OrderConfirmationUrl ?? string.Empty);
                currentParameterValues.Add("OrgArkConnectionData", this.OrgArkConnectionData ?? string.Empty);
                currentParameterValues.Add("OrderPurpose", string.IsNullOrEmpty(this.OrderPurpose) ? OrderPurposes[0].Second : this.OrderPurpose);
                //currentParameterValues.Add("CommitSequence", this.CommitSequence);
                return currentParameterValues;
            }

        #endregion

        #region Static Methods

        #endregion

    }

}
