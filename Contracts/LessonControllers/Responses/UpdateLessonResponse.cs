using System;
using System.Collections.Generic;
using System.Text;
using Database.Enums;

namespace Contracts.LessonControllers.Responses
{
    public class UpdateLessonResponse
    {
        public Guid Id {  get; set; }
        public ELessonStatus Status { get; set; }
    }
}
