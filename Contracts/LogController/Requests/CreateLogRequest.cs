using Database.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.LogController.Requests
{
    public class CreateLogRequest
    {
        public EKindLog Kind {  get; set; }
        public string Value { get; set; }
        public int StudentId { get; set; }
    }
}
