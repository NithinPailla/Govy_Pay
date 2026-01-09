using System;
using System.Collections.ObjectModel;

namespace GovPay
{
    public class SubmitOrderValidateEventArgs : EventArgs
    {       
        // Methods
        public SubmitOrderValidateEventArgs()
        {
            this.IsValid = true;
            this.ErrorMessages = new Collection<string>();
        }

        // Properties
        public Collection<string> ErrorMessages { get; private set; }
        public bool IsValid { get; set; }
    }
}