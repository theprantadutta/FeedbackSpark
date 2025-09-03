using FeedbackSpark.Core.DTOs;

namespace FeedbackSpark.Core.Interfaces;

public interface IFeedbackService
{
    Task<bool> SubmitFeedbackAsync(string publicId, SubmitFeedbackRequest request, FeedbackMetadata metadata);
    Task<FeedbackListResponse> GetFormFeedbackAsync(Guid userId, Guid formId, FeedbackListRequest request);
    Task<bool> DeleteFeedbackAsync(Guid userId, Guid feedbackId);
}
