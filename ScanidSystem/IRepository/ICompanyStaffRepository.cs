using ScanidSystem.Models;

namespace ScanidSystem.IRepository
{
    public interface ICompanyStaffRepository
    {
        Task<string> AddCompanyStaffAsync(
            AddCompanyStaffRequest request,
            long createdByUserId,
            string ipAddress
        );

        Task<string> UpdateCompanyStaffAsync(
            long staffId,
            UpdateCompanyStaffRequest request,
            long updatedByUserId,
            string ipAddress
        );

        Task<string> DeleteCompanyStaffAsync(
            long staffId,
            long deletedByUserId,
            string ipAddress
        );

        Task<List<CompanyStaffDto>> GetCompanyStaffAsync();
    }

}
