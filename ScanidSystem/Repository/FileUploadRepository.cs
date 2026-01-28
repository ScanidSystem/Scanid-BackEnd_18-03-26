using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Data;

namespace ScanidSystem.Repository
{
    public class FileUploadRepository : IFileUploadRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private readonly I_errorLogger _errorLogger;

        public FileUploadRepository(ISqlConnectionFactory sqlConnectionFactory, I_errorLogger i_ErrorLogger)
        {
            _connectionFactory = sqlConnectionFactory;
            _errorLogger = i_ErrorLogger;
        }
        public async Task<List<FileUploadModel>> GetFilesAsync(
        long schoolId,
        long sectionId,
        int isActive,
        DateTime? from,
        DateTime? to,
        string createdBy
    )
        {
            var files = new List<FileUploadModel>();

            using var con = _connectionFactory.CreateConnection();
            using (SqlCommand cmd = new SqlCommand("SP_FILE_UPLOAD_MANAGE", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ACTION", "SELECT");
                cmd.Parameters.AddWithValue("@SCHOOLID", schoolId);
                cmd.Parameters.AddWithValue("@ISACTIVE", isActive);
                cmd.Parameters.AddWithValue("@from", (object?)from ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@to", (object?)to ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CREATEDBY", createdBy);
                cmd.Parameters.AddWithValue("@sectionId", sectionId);

                await con.OpenAsync();

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        files.Add(new FileUploadModel
                        {
                            ID = Convert.ToInt32(dr["ID"]),
                            FileName = dr["FILENAME"].ToString(),
                            FilePath = dr["FILEPATH"].ToString(),
                            Email = dr["EMAIL"].ToString(),
                            Message = dr["MESSAGE"].ToString(),
                            CreatedBy = dr["CREATEDBY"].ToString(),
                            CreatedDate = Convert.ToDateTime(dr["CREATEDDATE"]),
                            UnseenCount = dr["UnseenCount"] == DBNull.Value ? 0 : Convert.ToInt32(dr["UnseenCount"]),
                            DownloadCount = dr["DownloadCount"] == DBNull.Value ? 0 : Convert.ToInt32(dr["DownloadCount"])
                        });
                    }
                }
            }

            return files;
        }

        public async Task<FileUploadModel?> GetFileByIdAsync(int id)
        {
            using var con = _connectionFactory.CreateConnection();
            using (SqlCommand cmd = new SqlCommand("SP_FILE_UPLOAD_MANAGE", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ACTION", "SELECT_BY_ID");
                cmd.Parameters.AddWithValue("@ID", id);

                await con.OpenAsync();

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    if (await dr.ReadAsync())
                    {
                        return new FileUploadModel
                        {
                            ID = Convert.ToInt32(dr["ID"]),
                            FileName = dr["FILENAME"].ToString(),
                            Message = dr["MESSAGE"].ToString(),
                            FilePath = dr["FILEPATH"].ToString(),
                            CreatedBy = dr["CREATEDBY"].ToString(),
                            CreatedDate = Convert.ToDateTime(dr["CREATEDDATE"])
                        };
                    }
                }
            }

            return null;
        }


        public async Task SaveFileInfoToDatabase(FileInfoModel model, string Action, string Filename, string UserId, string Email)
        {
            using var con = _connectionFactory.CreateConnection();
            SqlCommand cmd = new SqlCommand("SP_FILE_UPLOAD_MANAGE", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ACTION", "UPLOAD_ADMIN");
            cmd.Parameters.AddWithValue("@FILENAME", Filename);
            cmd.Parameters.AddWithValue("@FILEPATH", model.file_path_fileupload);
            cmd.Parameters.AddWithValue("@CREATEDBY", UserId);
            cmd.Parameters.AddWithValue("@CREATEDDATE", Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy HH:mm")));
            cmd.Parameters.AddWithValue("@EMAIL", Email);
            cmd.Parameters.AddWithValue("@MESSAGE", model.Message);
            cmd.Parameters.AddWithValue("@ISACTIVE", "1");
            cmd.Parameters.AddWithValue("@SCHOOLID", model.schoolId);
            cmd.Parameters.AddWithValue("@sectionId", model.SectionId);
            await con.OpenAsync();
            object result = cmd.ExecuteScalar();   // Read returned Inserted ID
            con.Close();
            if (result != null)
            {
                using var con1 = _connectionFactory.CreateConnection();
                SqlCommand cmd1 = new SqlCommand("SP_INSERT_FILE_MESSAGE", con1);
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@FILEID", result);
                cmd1.Parameters.AddWithValue("@SCHOOLID", model.schoolId);
                cmd1.Parameters.AddWithValue("@EMAILID", Email);
                cmd1.Parameters.AddWithValue("@MESSAGETEXT", model.Message);
                cmd1.Parameters.AddWithValue("@REPLIEDBY", UserId);
                cmd1.Parameters.AddWithValue("@REPLIEDDATE", DateTime.Now);
                cmd1.Parameters.AddWithValue("@USERTYPE", "1");
                cmd1.Parameters.AddWithValue("@sectionId", model.schoolId);
                await con1.OpenAsync();
                Object result1 = cmd1.ExecuteScalar();
                con1.Close();
                var columnData1 = new Dictionary<string, string>()
                       {
                           { "FILEID", result.ToString()??"" },
                           { "SCHOOLID", "School ID Session" },
                           { "EMAILID" ,"EmailID Session"},
                           { "MESSAGETEXT",model.Message ?? ""},
                           { "USERTYPE","1"},
                       };

            }
            var columnData = new Dictionary<string, string>()
                       {
                           { "FILENAME", Filename },
                           { "FILEPATH" ,model.file_path_fileupload ?? ""},
                           { "EMAIL",Email ?? ""},
                           { "MESSAGE",model.Message??"" },
                           { "ISACTIVE","1"},
                           { "SCHOOLID", Convert.ToString(model.schoolId)??"" },

                       };

        }

        public async Task<List<GetFileUploadModelData>> GetAllData(string Aciton, long schoolId, string from, string to, long Createdby)
        {
            List<GetFileUploadModelData> files = new List<GetFileUploadModelData>();
            try
            {
                using var con = _connectionFactory.CreateConnection();
                SqlCommand cmd = new SqlCommand("SP_FILE_UPLOAD_MANAGE", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ACTION", Aciton);
                cmd.Parameters.AddWithValue("@ISACTIVE", 1);
                cmd.Parameters.AddWithValue("@SCHOOLID", schoolId);
                //cmd.Parameters.AddWithValue("@from", (object?)from ?? DBNull.Value);
                //cmd.Parameters.AddWithValue("@to", (object?)to ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@from", null);
                cmd.Parameters.AddWithValue("@to", null);
                cmd.Parameters.AddWithValue("@CREATEDBY", Createdby);

                await con.OpenAsync();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    files.Add(new GetFileUploadModelData
                    {
                        ID = Convert.ToInt32(dr["ID"]),
                        FilePath = dr["FILEPATH"].ToString(),
                        SchoolName = dr["SCHOOLNAME"].ToString(),
                        FileName = dr["FILENAME"].ToString(),
                        Email = dr["EMAIL"].ToString(),
                        Message = dr["MESSAGE"].ToString(),
                        CreatedBy = dr["CREATEDBY"].ToString(),
                        CreatedDate = Convert.ToDateTime(dr["CREATEDDATE"]),
                        UnseenCount = Convert.ToInt32(dr["UnseenCount"]),
                        DownloadCount = dr["DownloadCount"] == DBNull.Value ? 0 : Convert.ToInt32(dr["DownloadCount"])
                    });
                }

                return files;

            }
            catch (Exception ex)
            {

                throw;
            }
            
        }
    }
}
