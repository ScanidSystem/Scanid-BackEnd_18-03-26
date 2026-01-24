using ScanidSystem.Models;

namespace ScanidSystem.IService
{
    public interface ISectionService
    {
        Task AddSectionAsync(SectionDto dto);
        Task MapSectionToSchoolAsync(long schoolId, int sectionId, long userId);
        Task<List<SectionDto>> GetSectionsBySchoolAsync(long schoolId);
        Task<List<SectionDto>> GetAllSectionsAsync();
        Task RemoveSectionFromSchoolAsync(long schoolId, int sectionId, long userId);
        Task DeactivateSectionAsync(int sectionId, long userId);
        Task<List<SectionTypeModel>> GetAllSectionType();
        Task<string> AddSectionTypeService(SectionTypeModel sectionType, int userid, string ipAddress);
        Task<string> DeleteSectionAsync(
                 long SectionId,
                 long deletedByUserId,
                 string ipAddress
             );

        Task<DbResponse> UpdateSectionAsyncService(
        long sectionTypeId,
        string sectionTypeName,
        string description,
        bool isActive,
        long userId,
        string ipAddress);
    }
}
