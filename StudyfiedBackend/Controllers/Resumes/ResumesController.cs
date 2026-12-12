using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Controllers.FlashCards;
using StudyfiedBackend.Models;
using System;

namespace StudyfiedBackend.Controllers.Resumes
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ResumesController : ControllerBase
    {
        private readonly IResumesService resumesService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public ResumesController(IResumesService resumesService)
        {
            this.resumesService = resumesService;
        }

        [HttpPost("getResume")]
        public Task<BaseResponse<Resume>> get(string[] encodedImages)
        {
            return resumesService.getResume(encodedImages);
        }

        [HttpPost("persistResume")]
        public Task<PrimitiveBaseResponse<bool>> persistResume(Resume resumeWithUserId)
        {
            return resumesService.persistResume(resumeWithUserId, UserId);
        }

        [HttpGet("getExistingResume")]
        public Task<BaseResponse<Resume>> getExistingResume(string id)
        {
            return resumesService.getExistingResume(id, UserId);
        }

        [HttpGet("getBatchExistingResume")]
        public Task<BaseResponse<List<Resume>>> getBatchExistingResume(string[] id)
        {
            return resumesService.getBatchExistingResume(id, UserId);
        }

        [HttpGet("getResumesByUserId")]
        public Task<BaseResponse<List<Resume>>> getResumesByUserId()
        {
            return resumesService.getResumesByUserId(UserId);
        }

        [HttpPut("updateResume")]
        public Task<PrimitiveBaseResponse<bool>> updateResume(Resume resume)
        {
            return resumesService.updateResume(resume, UserId);
        }

        [HttpDelete("deleteResume")]
        public Task<PrimitiveBaseResponse<bool>> deleteResume(string id)
        {
            return resumesService.deleteResume(id, UserId);
        }

        [HttpDelete("deleteBatchResume")]
        public Task<PrimitiveBaseResponse<bool>> deleteBatchResume(string[] id)
        {
            return resumesService.deleteBatchResume(id, UserId);
        }
    }
}
