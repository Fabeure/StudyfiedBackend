using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Controllers.FlashCards;
using StudyfiedBackend.Models;
using StudyfiedBackend.Validation;
using System;

namespace StudyfiedBackend.Controllers.Resumes
{
    [Authorize]
    [Route("api/v1/resumes")]
    [ApiController]
    public class ResumesController : ControllerBase
    {
        private readonly IResumesService resumesService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public ResumesController(IResumesService resumesService)
        {
            this.resumesService = resumesService;
        }

        [HttpPost("generate")]
        public Task<BaseResponse<Resume>> get([NoBlankItems] string[] encodedImages)
        {
            return resumesService.getResume(encodedImages);
        }

        [HttpPost]
        public Task<BaseResponse<Resume>> persistResume(Resume resumeWithUserId)
        {
            return resumesService.persistResume(resumeWithUserId, UserId);
        }

        [HttpGet("{id}")]
        public Task<BaseResponse<Resume>> getExistingResume(string id)
        {
            return resumesService.getExistingResume(id, UserId);
        }

        [HttpGet]
        public Task<BaseResponse<List<Resume>>> getResumes([FromQuery] string[] id)
        {
            return id.Length == 0 ? resumesService.getResumesByUserId(UserId) : resumesService.getBatchExistingResume(id, UserId);
        }

        [HttpPut("{id}")]
        public Task<PrimitiveBaseResponse<bool>> updateResume(string id, Resume resume)
        {
            resume.Id = id;
            return resumesService.updateResume(resume, UserId);
        }

        [HttpDelete("{id}")]
        public Task<PrimitiveBaseResponse<bool>> deleteResume(string id)
        {
            return resumesService.deleteResume(id, UserId);
        }

        [HttpDelete]
        public Task<PrimitiveBaseResponse<bool>> deleteBatchResume([FromQuery] string[] id)
        {
            return resumesService.deleteBatchResume(id, UserId);
        }
    }
}
