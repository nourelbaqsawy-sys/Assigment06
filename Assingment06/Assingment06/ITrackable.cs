using System;
using System.Collections.Generic;
using System.Text;

namespace Assingment06
{
    internal interface ITrackable
    {
        public string Status { get; set; }
        
        public void UpdateStatus(string status);

    }
}
