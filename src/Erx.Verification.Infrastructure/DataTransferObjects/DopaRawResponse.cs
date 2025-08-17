using System.Xml.Serialization;

namespace Erx.Verification.Infrastructure.DataTransferObjects
{
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.Serializable]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://www.w3.org/2003/05/soap-envelope")]
    [XmlRoot(Namespace = "http://www.w3.org/2003/05/soap-envelope", IsNullable = false)]
    public class Envelope
    {

        private EnvelopeBody _bodyField;

        /// <remarks/>
        public EnvelopeBody Body
        {
            get => _bodyField;
            set => _bodyField = value;
        }
    }

    /// <remarks/>
    [System.Serializable]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://www.w3.org/2003/05/soap-envelope")]
    public class EnvelopeBody
    {

        private CheckCardByLaserResponse _checkCardByLaserResponseField;

        /// <remarks/>
        [XmlElement(Namespace = "http://tempuri.org/")]
        public CheckCardByLaserResponse CheckCardByLaserResponse
        {
            get => _checkCardByLaserResponseField;
            set => _checkCardByLaserResponseField = value;
        }
    }

    /// <remarks/>
    [System.Serializable]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://tempuri.org/")]
    [XmlRoot(Namespace = "http://tempuri.org/", IsNullable = false)]
    public class CheckCardByLaserResponse
    {

        private CheckCardByLaserResponseCheckCardByLaserResult _checkCardByLaserResultField;

        /// <remarks/>
        public CheckCardByLaserResponseCheckCardByLaserResult CheckCardByLaserResult
        {
            get => _checkCardByLaserResultField;
            set => _checkCardByLaserResultField = value;
        }
    }

    /// <remarks/>
    [System.Serializable]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://tempuri.org/")]
    public class CheckCardByLaserResponseCheckCardByLaserResult
    {

        private bool _isErrorField;

        private string _errorMessageField;

        private int _codeField;

        private string _descField;

        /// <remarks/>
        public bool IsError
        {
            get => _isErrorField;
            set => _isErrorField = value;
        }

        /// <remarks/>
        public string ErrorMessage
        {
            get => _errorMessageField;
            set => _errorMessageField = value;
        }

        /// <remarks/>
        public int Code
        {
            get => _codeField;
            set => _codeField = value;
        }

        /// <remarks/>
        public string Desc
        {
            get => _descField;
            set => _descField = value;
        }
    }
}
