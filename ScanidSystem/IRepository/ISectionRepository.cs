using ScanidSystem.Models;

namespace ScanidSystem.IRepository
{
    public interface ISectionRepository
    {
        Task AddSectionAsync(SectionDto dto);
        Task MapSectionToSchoolAsync(long schoolId, int sectionId, long userId);
        Task<List<SectionDto>> GetSectionsBySchoolAsync(long schoolId);
        Task<List<SectionDto>> GetAllSectionsAsync();
        Task RemoveSectionFromSchoolAsync(long schoolId, int sectionId, long userId);
        Task DeactivateSectionAsync(int sectionId, long userId);
        Task<List<SectionTypeModel>> GetAllSectionTypeRepo();
        Task<string> AddSectionType(SectionTypeModel sectionType,int userid, string ipAddress);
        Task<string> DeleteSectionAsync(
                 long SchoolId,
                 long deletedByUserId,
                 string ipAddress
             );
        Task<DbResponse> UpdateSectionTypeDataAsync(
        long sectionTypeId,
        string sectionTypeName,
        string description,
        bool isActive,
        long userId,
        string ipAddress);
    }
}
