using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.MainMenu
{
    public class StudentInfo
    {
        public string Name { get; set; }
        public bool IsTemporary { get; set; }
        public int Id { get; set; }
        public List<string> Description { get; set; } = new List<string>();
    }
}
