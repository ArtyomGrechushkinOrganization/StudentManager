using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.LogController.Responses
{
    public class GetLogResponse
    {
        public List<StudentLogGetResponseModel> Logs { get; set; }

    }
}
