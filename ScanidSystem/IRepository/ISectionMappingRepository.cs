using ScanidSystem.Models;

namespace ScanidSystem.IRepository
{
    public interface ISectionMappingRepository
    {
        Task<DbResponse> AddSectionMapping(SectionModel sectionModel, FilePathModel md, long userId, string ipAddress);
        Task<List<SectionViewModel>> GetSectionDashboardAsync();
        Task<DbResponse> DeleteSectionMapping(long SectionId, long userId,string ipAddress);
    }
}
