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
    }
}
