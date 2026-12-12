using DotnetGeminiSDK.Client.Interfaces;
using StudyfiedBackend.Models;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Controllers.Gemini;
using StudyfiedBackend.DataLayer;
using Spire.Pdf;
using Spire.Pdf.Graphics;
using System.Drawing;
using System.Drawing.Imaging;
using StudyfiedBackend.DataLayer.Repositories.GenericMongoRepository;
using MongoDB.Driver;


namespace StudyfiedBackend.Controllers.Resumes
{
    public class ResumesService:IResumesService
    {
        private readonly IGeminiClient _geminiClient;
        private readonly IMongoRepository<Resume> _resumeRepository;

        public ResumesService(IGeminiClient geminiClient, IMongoContext context)
        {
            _geminiClient = geminiClient;
            _resumeRepository = context.GetRepository<Resume>();
        }

        public async Task<BaseResponse<Resume>> getResume(string[] encodedImages)
        {
            if (encodedImages.Any(base64image => string.IsNullOrEmpty(base64image)) || encodedImages.Count() == 0)
            {
                return new BaseResponse<Resume>(ResultCodeEnum.BadRequest, null, "Invalid images, please try again.");
            }

            string prompt = PromptHelper.addHelperToPrompt("", 2, 0);

            for (int attempt = 1; attempt <= GenericGeminiClient.MaxAttempts; attempt++)
            {
                await GenericGeminiClient.WaitBeforeAttempt(attempt);
                Resume resumeResult = new Resume();

                for (int i = 0; i < encodedImages.Count(); i++)
                {
                    using (MemoryStream ms2 = new MemoryStream())
                    {

                        string base64image = encodedImages[i];

                        var geminiResponse = await GenericGeminiClient.getImagePrompt(_geminiClient, prompt, base64image);

                        if (geminiResponse != null)
                        {
                            var detailledImageContent = geminiResponse.Candidates[0].Content.Parts[0].Text;
                            var imageContentToSummarize = PromptHelper.addHelperToPrompt(detailledImageContent, 2, 0);

                            var summarizedImageContent = await GenericGeminiClient.GetTextPrompt(_geminiClient, imageContentToSummarize);

                            if (summarizedImageContent != null)
                            {
                                ResumesHelpers.processResumesResponse(resumeResult, summarizedImageContent);
                            }
                        }
                        else
                        {
                            return new BaseResponse<Resume>(ResultCodeEnum.Failed, null, "gemini response is null");
                        }
                    }
                }

                if (resumeResult.IsCompleteFor(encodedImages.Count()))
                {
                    return new BaseResponse<Resume>(ResultCodeEnum.Success, resumeResult, "Succesfully fetched Resume");
                }
            }
            return new BaseResponse<Resume>(ResultCodeEnum.Failed, null, "Could not summarize the images, please try again.");
        }

        public async Task<PrimitiveBaseResponse<bool>> persistResume(Resume resumeWithUserId, string userId)
        {
            resumeWithUserId.UserId = userId;
            Resume addedResume = await _resumeRepository.CreateAsync(resumeWithUserId);
            if (addedResume != null)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"Resume added successfully for user {resumeWithUserId.UserId}");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, $"Resume not added for user {resumeWithUserId.UserId}");
        }

        public async Task<BaseResponse<Resume>> getExistingResume(string id, string userId)
        {
            Resume resume = await _resumeRepository.GetByIdAsync(id);
            if (resume != null && resume.IsOwnedBy(userId))
            {
                return new BaseResponse<Resume>(ResultCodeEnum.Success, resume, $"Successfully fetched resume {resume.Id}");
            }
            return new BaseResponse<Resume>(ResultCodeEnum.NotFound, null, $"No resume with id {id} found");
        }

        public async Task<BaseResponse<List<Resume>>> getBatchExistingResume(string[] id, string userId)
        {
            List<Resume> resumes = (await _resumeRepository.GetDocumentsByIdsAsync(id)).Where(item => item.IsOwnedBy(userId)).ToList();
            if (resumes != null)
            {
                return new BaseResponse<List<Resume>>(ResultCodeEnum.Success, resumes, "resumes fetched");
            }
            return new BaseResponse<List<Resume>>(ResultCodeEnum.Failed, null, "failed to fetch resumes");
        }

        public async Task<PrimitiveBaseResponse<bool>> updateResume(Resume updatedResume, string userId)
        {
            if (updatedResume == null || string.IsNullOrEmpty(updatedResume.Id))
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.BadRequest, false, "Resume not found");
            }
            Resume existing = await _resumeRepository.GetByIdAsync(updatedResume.Id);
            if (existing == null || !existing.IsOwnedBy(userId))
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.NotFound, false, "Resume not found");
            }
            updatedResume.UserId = userId;
            bool updated = await _resumeRepository.UpdateAsync(updatedResume.Id, updatedResume);
            if (updated)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"Resume updated successfully for user {updatedResume.UserId}");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, $"Resume not updated for user {updatedResume.UserId}");
        }

        public async Task<PrimitiveBaseResponse<bool>> deleteResume(string id, string userId)
        {
            Resume existing = await _resumeRepository.GetByIdAsync(id);
            bool deleted = existing != null && existing.IsOwnedBy(userId) && await _resumeRepository.DeleteAsync(id);
            if (deleted)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"Resume with id : {id} deleted successfully");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.NotFound, false, $"Resume not deleted");
        }

        public async Task<PrimitiveBaseResponse<bool>> deleteBatchResume(string[] id, string userId)
        {
            var existing = await _resumeRepository.GetDocumentsByIdsAsync(id);
            bool deleted = existing.All(item => item.IsOwnedBy(userId)) && await _resumeRepository.BatchDelete(id);
            if (deleted)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"Resumes with ids : {id} deleted successfully");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.NotFound, false, $"Resumes not deleted");
        }

        public async Task<BaseResponse<List<Resume>>> getResumesByUserId(string userId)
        {
            var filter = Builders<Resume>.Filter.Eq(resume => resume.UserId, userId);
            List<Resume> resumes = (await _resumeRepository.GetByFilter(filter)).ToList();

            if (resumes != null)
            {
                return new BaseResponse<List<Resume>>(ResultCodeEnum.Success, resumes, $"found {resumes.Count()} resumes with user id : {userId}");
            }
            return new BaseResponse<List<Resume>>(ResultCodeEnum.Failed, null, "failed to fetch resumes");
        }
    }
}
