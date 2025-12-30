using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Entities
{
    public class Log
    {
        public int LogId { get; set; }
        public string Level { get; set; } = string.Empty; 
        public string Message { get; set; } = string.Empty;
        public string Exception {  get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
