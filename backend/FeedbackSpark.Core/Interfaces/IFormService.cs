using FeedbackSpark.Core.DTOs;

namespace FeedbackSpark.Core.Interfaces;

public interface IFormService
{
    Task<FormResponse> CreateFormAsync(Guid userId, CreateFormRequest request);
    Task<List<FormResponse>> GetUserFormsAsync(Guid userId);
    Task<FormResponse?> GetFormAsync(Guid userId, Guid formId);
    Task<PublicFormResponse?> GetPublicFormAsync(string publicId);
    Task<FormResponse?> UpdateFormAsync(Guid userId, Guid formId, UpdateFormRequest request);
    Task<bool> DeleteFormAsync(Guid userId, Guid formId);
    Task<bool> FormExistsAsync(string publicId);
}
