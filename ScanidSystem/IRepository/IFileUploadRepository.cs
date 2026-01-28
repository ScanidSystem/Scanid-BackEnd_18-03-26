using ScanidSystem.Models;

namespace ScanidSystem.IRepository
{
    public interface IFileUploadRepository
    {
        Task<List<FileUploadModel>> GetFilesAsync(
        long schoolId,
        long sectionId,
        int isActive,
        DateTime? from,
        DateTime? to,
        string createdBy        
    );
        Task<FileUploadModel?> GetFileByIdAsync(int id);
        Task SaveFileInfoToDatabase(FileInfoModel model, string Action, string Filename, string UserId, string Email);
        Task<List<GetFileUploadModelData>> GetAllData(string Aciton,long schoolId,string from,string to,long Createdby);
    }
}
