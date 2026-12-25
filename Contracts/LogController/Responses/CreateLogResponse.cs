using Database.Enums;
using Database.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.LogController.Responses
{
    public class CreateLogResponse
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public int StudentId { get; set; }
        public string Value { get; set; }
        public EKindLog Kind { get; set; }
        public ELogStatus? Status { get; set; }

    }
}
