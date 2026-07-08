using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.Models
{
    public class AlarmRecord
    {
        public long Id { get; set; }
        public string AlarmType { get; set; } = string.Empty; // "TempHigh"/"TempLow"/...
        public double AlarmValue { get; set; }
        public string Level { get; set; } = string.Empty; // "Warning"/"Critical"
        public DateTime RecordTime { get; set; }
        public bool Confirmed { get; set; }
    }
}
