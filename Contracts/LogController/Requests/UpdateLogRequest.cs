using Database.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.LogController.Requests
{
    public class UpdateLogRequest
    {
        public Guid Id { get; set; }
        public string Value { get; set; }
        public EKindLog Kind { get; set; }
        public ELogStatus Status { get; set; }
    }
}
