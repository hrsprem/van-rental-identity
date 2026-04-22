using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Domain.Common
{
    public class BaseAuditableEntity
    {
        public DateTime CreatedOn { get; protected set; }
        public string CreatedBy { get; protected set; }
        public DateTime? UpdatedOn { get; protected set; }
        public string? UpdatedBy { get; protected set; }

        // We can add methods here later to allow the Application layer to set these
        // when we wire up our EF Core Interceptors.
        public void SetCreationAudit(string createdBy)
        {
            CreatedOn = DateTime.UtcNow;
            CreatedBy = createdBy;
        }

        public void SetUpdateAudit(string updatedBy)
        {
            UpdatedOn = DateTime.UtcNow;
            UpdatedBy = updatedBy;
        }
    }
}
