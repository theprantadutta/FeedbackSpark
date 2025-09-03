using System.Text.Json;
using FeedbackSpark.Core.DTOs;
using FeedbackSpark.Core.Entities;
using FeedbackSpark.Core.Interfaces;

namespace FeedbackSpark.Core.Services;

public class FormService : IFormService
{
    private readonly IRepository<Form> _formRepository;
    private readonly IRepository<FeedbackEntry> _feedbackRepository;

    public FormService(IRepository<Form> formRepository, IRepository<FeedbackEntry> feedbackRepository)
    {
        _formRepository = formRepository;
        _feedbackRepository = feedbackRepository;
    }

    public async Task<FormResponse> CreateFormAsync(Guid userId, CreateFormRequest request)
    {
        var publicId = await GenerateUniquePublicIdAsync();
        
        var form = new Form
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = request.Title,
            Description = request.Description,
            PublicId = publicId,
            Settings = JsonSerializer.Serialize(request.Settings ?? new FormSettings()),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _formRepository.AddAsync(form);

        return await MapToFormResponseAsync(form);
    }

    public async Task<List<FormResponse>> GetUserFormsAsync(Guid userId)
    {
        var forms = await _formRepository.GetWhereAsync(f => f.UserId == userId);
        var responses = new List<FormResponse>();

        foreach (var form in forms)
        {
            responses.Add(await MapToFormResponseAsync(form));
        }

        return responses.OrderByDescending(f => f.CreatedAt).ToList();
    }

    public async Task<FormResponse?> GetFormAsync(Guid userId, Guid formId)
    {
        var form = await _formRepository.GetFirstAsync(f => f.Id == formId && f.UserId == userId);
        if (form == null)
            return null;

        return await MapToFormResponseAsync(form);
    }

    public async Task<PublicFormResponse?> GetPublicFormAsync(string publicId)
    {
        var form = await _formRepository.GetFirstAsync(f => f.PublicId == publicId && f.IsActive);
        if (form == null)
            return null;

        var settings = JsonSerializer.Deserialize<FormSettings>(form.Settings) ?? new FormSettings();

        return new PublicFormResponse
        {
            Title = form.Title,
            Description = form.Description,
            Settings = settings
        };
    }

    public async Task<FormResponse?> UpdateFormAsync(Guid userId, Guid formId, UpdateFormRequest request)
    {
        var form = await _formRepository.GetFirstAsync(f => f.Id == formId && f.UserId == userId);
        if (form == null)
            return null;

        form.Title = request.Title;
        form.Description = request.Description;
        form.Settings = JsonSerializer.Serialize(request.Settings ?? new FormSettings());
        form.IsActive = request.IsActive;
        form.UpdatedAt = DateTime.UtcNow;

        await _formRepository.UpdateAsync(form);

        return await MapToFormResponseAsync(form);
    }

    public async Task<bool> DeleteFormAsync(Guid userId, Guid formId)
    {
        var form = await _formRepository.GetFirstAsync(f => f.Id == formId && f.UserId == userId);
        if (form == null)
            return false;

        await _formRepository.DeleteAsync(form);
        return true;
    }

    public async Task<bool> FormExistsAsync(string publicId)
    {
        return await _formRepository.ExistsAsync(f => f.PublicId == publicId && f.IsActive);
    }

    private async Task<FormResponse> MapToFormResponseAsync(Form form)
    {
        var feedbackCount = await _feedbackRepository.CountAsync(f => f.FormId == form.Id);
        var feedbackEntries = await _feedbackRepository.GetWhereAsync(f => f.FormId == form.Id);
        var averageRating = feedbackEntries.Any() ? feedbackEntries.Average(f => f.Rating) : 0;

        var settings = JsonSerializer.Deserialize<FormSettings>(form.Settings) ?? new FormSettings();

        return new FormResponse
        {
            Id = form.Id,
            Title = form.Title,
            Description = form.Description,
            PublicId = form.PublicId,
            Settings = settings,
            IsActive = form.IsActive,
            CreatedAt = form.CreatedAt,
            FeedbackCount = feedbackCount,
            AverageRating = Math.Round(averageRating, 1)
        };
    }

    private async Task<string> GenerateUniquePublicIdAsync()
    {
        string publicId;
        bool exists;
        
        do
        {
            publicId = GenerateRandomString(8);
            exists = await _formRepository.ExistsAsync(f => f.PublicId == publicId);
        } while (exists);

        return publicId;
    }

    private static string GenerateRandomString(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
