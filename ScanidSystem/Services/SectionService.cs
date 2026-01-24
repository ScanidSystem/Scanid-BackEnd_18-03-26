using ScanidSystem.IRepository;
using ScanidSystem.IService;
using ScanidSystem.Models;

namespace ScanidSystem.Services
{
    public class SectionService : ISectionService
    {
        private readonly ISectionRepository _repository;

        public SectionService(ISectionRepository repository)
        {
            _repository = repository;
        }

        public Task AddSectionAsync(SectionDto dto)
            => _repository.AddSectionAsync(dto);

        public Task MapSectionToSchoolAsync(long schoolId, int sectionId, long userId)
            => _repository.MapSectionToSchoolAsync(schoolId, sectionId, userId);

        public Task<List<SectionDto>> GetSectionsBySchoolAsync(long schoolId)
            => _repository.GetSectionsBySchoolAsync(schoolId);

        public Task<List<SectionDto>> GetAllSectionsAsync()
        => _repository.GetAllSectionsAsync();

        public Task RemoveSectionFromSchoolAsync(
            long schoolId,
            int sectionId,
            long userId)
            => _repository.RemoveSectionFromSchoolAsync(schoolId, sectionId, userId);

        public Task DeactivateSectionAsync(int sectionId, long userId)
            => _repository.DeactivateSectionAsync(sectionId, userId);

        public async Task<List<SectionTypeModel>> GetAllSectionType()        
            => await _repository.GetAllSectionTypeRepo();

        public async Task<string> AddSectionTypeService(SectionTypeModel sectionType, int userid, string ipAddress)
        => await _repository.AddSectionType(sectionType, userid, ipAddress);

        
        public async Task<string> DeleteSectionAsync(long SectionId, long deletedByUserId, string ipAddress)
        => await _repository.DeleteSectionAsync(SectionId, deletedByUserId, ipAddress);

        public async Task<DbResponse> UpdateSectionAsyncService(long sectionTypeId, string sectionTypeName, string description, bool isActive, long userId, string ipAddress)
        => await _repository.UpdateSectionTypeDataAsync(sectionTypeId, sectionTypeName, description, isActive, userId, ipAddress);
    }

}
