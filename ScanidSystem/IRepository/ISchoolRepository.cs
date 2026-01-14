using ScanidSystem.Models;

namespace ScanidSystem.IRepository
{
    public interface ISchoolRepository
    {
        Task<string> AddSchoolWithUserAsync(
        AddSchoolRequest request,
        long createdByUserId,
        string ipAddress
    );

        Task<string> UpdateSchoolAsync(
            long schoolId,
            string schoolName,
            string address,
            string contact,
            long updatedByUserId,
            string ipAddress
        );

        Task<string> DeleteSchoolAsync(
            long schoolId,
            long deletedByUserId,
            string ipAddress
        );

        Task<List<SchoolDashboardDto>> GetSchoolDashboardAsync();
    }
}
