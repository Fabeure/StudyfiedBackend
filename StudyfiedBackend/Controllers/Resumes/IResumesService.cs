using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Resumes
{
    public interface IResumesService
    {
        public Task<BaseResponse<Resume>> getResume(string[] encodedImages, string token);
        public Task<PrimitiveBaseResponse<bool>> persistResume(Resume resumeWithUserId);
        public Task<BaseResponse<Resume>> getExistingResume(string id);
        public Task<BaseResponse<List<Resume>>> getBatchExistingResume(string[] id);
        public Task<BaseResponse<List<Resume>>> getResumesByUserId(string userId);
        public Task<BaseResponse<List<Resume>>> getAllResumes();
        public Task<PrimitiveBaseResponse<bool>> deleteResume(string id);
        public Task<PrimitiveBaseResponse<bool>> updateResume(Resume updatedResume);
        public Task<PrimitiveBaseResponse<bool>> deleteBatchResume(string[] id);

    }
}
