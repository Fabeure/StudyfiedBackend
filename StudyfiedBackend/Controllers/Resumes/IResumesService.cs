using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Resumes
{
    public interface IResumesService
    {
        public Task<BaseResponse<Resume>> getResume(string[] encodedImages);
        public Task<PrimitiveBaseResponse<bool>> persistResume(Resume resumeWithUserId, string userId);
        public Task<BaseResponse<Resume>> getExistingResume(string id, string userId);
        public Task<BaseResponse<List<Resume>>> getBatchExistingResume(string[] id, string userId);
        public Task<BaseResponse<List<Resume>>> getResumesByUserId(string userId);
        public Task<PrimitiveBaseResponse<bool>> deleteResume(string id, string userId);
        public Task<PrimitiveBaseResponse<bool>> updateResume(Resume updatedResume, string userId);
        public Task<PrimitiveBaseResponse<bool>> deleteBatchResume(string[] id, string userId);

    }
}
