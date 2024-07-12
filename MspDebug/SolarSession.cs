using MSPCS.AMF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Titanium.Web.Proxy.Http;

namespace MspDebug
{
    public class SolarSession
    {

        public readonly struct ContentTypes
        {
            //public const string TEXT_HTML = "text/html"; Not needed for this project.
            public const string APPLICATION_AMF = "application/x-amf";
            public const string APPLICATION_JSON = "application/json";
        }

        public int SessionIndex { get; set; }
        public string FullURI { get; set; }
        public string APIMethod { get; set; }
        public HeaderCollection ReqHeaders { get; set; }
        public DesouAMFClient ReqBody { get; set; }
        public HeaderCollection ResHeaders { get; set; }
        public DesouAMFClient ResBody { get; set; }
        public TaskCompletionSource<bool> ReqBreakpointCompleted { get; set; } = new TaskCompletionSource<bool>();
        public TaskCompletionSource<bool> ResBreakpointCompleted { get; set; } = new TaskCompletionSource<bool>();

        public SolarSession() { }

    }
}
