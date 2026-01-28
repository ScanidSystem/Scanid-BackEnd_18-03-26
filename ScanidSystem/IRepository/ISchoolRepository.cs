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
            long SchoolId,
            string schoolName,
            string address,
            string contact,
            long updatedByUserId,
            string ipAddress,string schoolPhotoPath
        );

        Task<string> DeleteSchoolAsync(
            long SchoolId,
            long deletedByUserId,
            string ipAddress
        );

        Task<List<SchoolDashboardDto>> GetSchoolDashboardAsync();
    }
}
