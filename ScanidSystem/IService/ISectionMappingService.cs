using ScanidSystem.Models;

namespace ScanidSystem.IService
{
    public interface ISectionMappingService
    {
        Task<DbResponse> AddSectionMappingService(
           SectionModel sectionModel,FilePathModel md,
           long userId,
           string ipAddress);
        Task<List<SectionViewModel>> GetSectionDashboardAsyncService();

        Task<DbResponse> DeleteSectionMappingService(long SectionId, long userId, string ipAddress);

    }
}
