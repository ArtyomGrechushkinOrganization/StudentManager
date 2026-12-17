using System;
using System.Collections.Generic;
using System.Text;

namespace Scheduler
{
    public class JsonToObjectLesson
    {
        public string Summary {  get; set; }
        public CallendarDateTime Start { get; set; }
        public CallendarDateTime End { get; set; }
        public string? HtmlLink { get; set; }

    }
}
