using ScanidSystem.IRepository;
using ScanidSystem.IService;
using ScanidSystem.Models;

namespace ScanidSystem.Services
{
    public class SectionMappingService : ISectionMappingService
    {
        private readonly ISectionMappingRepository _sectionMappingRepository;
        public SectionMappingService(ISectionMappingRepository sectionMappingRepository)
        {
            _sectionMappingRepository = sectionMappingRepository;
        }
        public Task<DbResponse> AddSectionMappingService(SectionModel sectionModel, FilePathModel md, long userId, string ipAddress)
         => _sectionMappingRepository.AddSectionMapping(sectionModel, md, userId, ipAddress);

        public Task<DbResponse> DeleteSectionMappingService(long SectionId, long userId, string ipAddress)
        => _sectionMappingRepository.DeleteSectionMapping(SectionId, userId, ipAddress);

        public Task<List<SectionViewModel>> GetSectionDashboardAsyncService()
        => _sectionMappingRepository.GetSectionDashboardAsync();
    }
}
