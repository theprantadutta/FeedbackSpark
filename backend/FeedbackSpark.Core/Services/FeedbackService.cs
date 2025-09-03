using System.Text.Json;
using FeedbackSpark.Core.DTOs;
using FeedbackSpark.Core.Entities;
using FeedbackSpark.Core.Interfaces;

namespace FeedbackSpark.Core.Services;

public class FeedbackService : IFeedbackService
{
    private readonly IRepository<Form> _formRepository;
    private readonly IRepository<FeedbackEntry> _feedbackRepository;

    public FeedbackService(IRepository<Form> formRepository, IRepository<FeedbackEntry> feedbackRepository)
    {
        _formRepository = formRepository;
        _feedbackRepository = feedbackRepository;
    }

    public async Task<bool> SubmitFeedbackAsync(string publicId, SubmitFeedbackRequest request, FeedbackMetadata metadata)
    {
        var form = await _formRepository.GetFirstAsync(f => f.PublicId == publicId && f.IsActive);
        if (form == null)
            return false;

        var feedbackEntry = new FeedbackEntry
        {
            Id = Guid.NewGuid(),
            FormId = form.Id,
            Rating = request.Rating,
            Message = request.Message,
            UserEmail = request.UserEmail,
            Metadata = JsonSerializer.Serialize(metadata),
            CreatedAt = DateTime.UtcNow
        };

        await _feedbackRepository.AddAsync(feedbackEntry);
        return true;
    }

    public async Task<FeedbackListResponse> GetFormFeedbackAsync(Guid userId, Guid formId, FeedbackListRequest request)
    {
        // First verify the form belongs to the user
        var form = await _formRepository.GetFirstAsync(f => f.Id == formId && f.UserId == userId);
        if (form == null)
        {
            return new FeedbackListResponse();
        }

        // Build query
        var query = await _feedbackRepository.GetWhereAsync(f => f.FormId == formId);

        // Apply filters
        if (request.FromDate.HasValue)
            query = query.Where(f => f.CreatedAt >= request.FromDate.Value).ToList();

        if (request.ToDate.HasValue)
            query = query.Where(f => f.CreatedAt <= request.ToDate.Value).ToList();

        if (request.MinRating.HasValue)
            query = query.Where(f => f.Rating >= request.MinRating.Value).ToList();

        if (request.MaxRating.HasValue)
            query = query.Where(f => f.Rating <= request.MaxRating.Value).ToList();

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(f => 
                f.Message.ToLower().Contains(searchTerm) || 
                (f.UserEmail != null && f.UserEmail.ToLower().Contains(searchTerm))
            ).ToList();
        }

        var totalCount = query.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        // Apply pagination
        var items = query
            .OrderByDescending(f => f.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(MapToFeedbackResponse)
            .ToList();

        return new FeedbackListResponse
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };
    }

    public async Task<bool> DeleteFeedbackAsync(Guid userId, Guid feedbackId)
    {
        var feedback = await _feedbackRepository.GetByIdAsync(feedbackId);
        if (feedback == null)
            return false;

        // Verify the feedback belongs to a form owned by the user
        var form = await _formRepository.GetFirstAsync(f => f.Id == feedback.FormId && f.UserId == userId);
        if (form == null)
            return false;

        await _feedbackRepository.DeleteAsync(feedback);
        return true;
    }

    private static FeedbackResponse MapToFeedbackResponse(FeedbackEntry entry)
    {
        var metadata = JsonSerializer.Deserialize<FeedbackMetadata>(entry.Metadata) ?? new FeedbackMetadata();

        return new FeedbackResponse
        {
            Id = entry.Id,
            Rating = entry.Rating,
            Message = entry.Message,
            UserEmail = entry.UserEmail,
            CreatedAt = entry.CreatedAt,
            Metadata = metadata
        };
    }
}
