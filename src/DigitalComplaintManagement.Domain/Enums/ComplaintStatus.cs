using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalComplaintManagement.Domain.Enums
{
   public enum ComplaintStatus : byte
    {
        Raised = 1,
        Assigned = 2,
        InProgress = 3,
        Resolved = 4,
        Closed = 5

    }
}
