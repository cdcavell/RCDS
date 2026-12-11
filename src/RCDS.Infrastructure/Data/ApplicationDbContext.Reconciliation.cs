using Microsoft.EntityFrameworkCore;
using RCDS.Infrastructure.Data.Entities;

namespace RCDS.Infrastructure.Data;

public sealed partial class ApplicationDbContext
{
    public DbSet<ApplicationAuditReconciliationFinding> ApplicationAuditReconciliationFindings =>
        Set<ApplicationAuditReconciliationFinding>();

    public DbSet<ApplicationAuditReconciliationRemediation> ApplicationAuditReconciliationRemediations =>
        Set<ApplicationAuditReconciliationRemediation>();
}
