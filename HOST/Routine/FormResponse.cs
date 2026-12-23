using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HOST
{
    internal class FormResponse
    {
        private int? percentage;
        private string textlog;
        private string[] versions;
        private bool status;

        public FormResponse(int? percentage, string textlog, string[] versions, bool status)
        {
            this.percentage = percentage;
            this.textlog = textlog;
            this.versions = versions;
            this.status = status;
        }

        public string Textlog { get => textlog; set => textlog = value; }
        public string[] Versions { get => versions; set => versions = value; }
        public int? Percentage { get => percentage; set => percentage = value; }
        public bool Status { get => status; set => status = value; }
    }
}
