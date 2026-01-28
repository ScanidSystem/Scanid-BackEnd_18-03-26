using ScanidSystem.Models;

namespace ScanidSystem.IService
{
    public interface IFileUploadService
    {
        Task<List<FileUploadModel>> GetFilesAsyncService(
        long schoolId,
        long sectionId,
        int isActive,
        DateTime? from,
        DateTime? to,
        string createdBy
    );

        Task<FileUploadModel?> GetFileByIdAsyncService(int id);

        Task SaveFileInfoToDatabase(FileInfoModel model, string Action, string Filename, string UserId,string Email);
        Task<List<GetFileUploadModelData>>GetAllData(string Aciton, long schoolId, string from, string to, long Createdby);
    }
}
