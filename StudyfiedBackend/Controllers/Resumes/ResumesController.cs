using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Controllers.FlashCards;
using StudyfiedBackend.Models;
using System;

namespace StudyfiedBackend.Controllers.Resumes
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumesController : ControllerBase
    {
        private readonly IResumesService resumesService;

        public ResumesController(IResumesService resumesService)
        {
            this.resumesService = resumesService;
        }

        [Authorize]
        [HttpPost("getResume")]
        public Task<BaseResponse<Resume>> get(string[] encodedImages)
        {
            return resumesService.getResume(encodedImages);
        }

        [HttpPost("persistResume")]
        public Task<PrimitiveBaseResponse<bool>> persistResume(Resume resumeWithUserId)
        {
            return resumesService.persistResume(resumeWithUserId);
        }

        [HttpGet("getExistingResume")]
        public Task<BaseResponse<Resume>> getExistingResume(string id)
        {
            return resumesService.getExistingResume(id);
        }

        [HttpGet("getBatchExistingResume")]
        public Task<BaseResponse<List<Resume>>> getBatchExistingResume(string[] id)
        {
            return resumesService.getBatchExistingResume(id);
        }

        [HttpGet("getResumesByUserId")]
        public Task<BaseResponse<List<Resume>>> getResumesByUserId(string userId)
        {
            return resumesService.getResumesByUserId(userId);
        }

        [HttpGet("getAllResumes")]
        public Task<BaseResponse<List<Resume>>> getAllResumes()
        {
            return resumesService.getAllResumes();
        }

        [HttpPut("updateResume")]
        public Task<PrimitiveBaseResponse<bool>> updateResume(Resume resume)
        {
            return resumesService.updateResume(resume);
        }

        [HttpDelete("deleteResume")]
        public Task<PrimitiveBaseResponse<bool>> deleteResume(string id)
        {
            return resumesService.deleteResume(id);
        }

        [HttpDelete("deleteBatchResume")]
        public Task<PrimitiveBaseResponse<bool>> deleteBatchResume(string[] id)
        {
            return resumesService.deleteBatchResume(id);
        }
    }
}
