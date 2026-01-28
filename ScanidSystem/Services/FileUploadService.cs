using ScanidSystem.IRepository;
using ScanidSystem.IService;
using ScanidSystem.Models;

namespace ScanidSystem.Services
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IFileUploadRepository fileUploadRepository;

        public FileUploadService(IFileUploadRepository _fileUploadRepository)
        {
            fileUploadRepository = _fileUploadRepository;
        }

        public async Task<List<GetFileUploadModelData>> GetAllData(string Aciton, long schoolId, string from, string to, long Createdby)
        =>await fileUploadRepository.GetAllData(Aciton, schoolId, from, to, Createdby);

        public Task<FileUploadModel?> GetFileByIdAsyncService(int id)
        =>fileUploadRepository.GetFileByIdAsync(id);

        public Task<List<FileUploadModel>> GetFilesAsyncService(long schoolId,long sectionId, int isActive, DateTime? from, DateTime? to, string createdBy)
        =>fileUploadRepository.GetFilesAsync(schoolId,sectionId, isActive, from, to, createdBy);

        
        public Task SaveFileInfoToDatabase(FileInfoModel model, string Action, string Filename, string UserId, string Email)
        =>fileUploadRepository.SaveFileInfoToDatabase(model, Action, Filename, UserId, Email);
    }
}
