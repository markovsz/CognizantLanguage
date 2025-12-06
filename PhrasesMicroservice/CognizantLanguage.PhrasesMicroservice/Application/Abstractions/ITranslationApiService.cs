using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;

namespace Application.Abstractions;

public interface ITranslationApiService
{
    Task<TextTranslationOutgoingDto> TranslateAsync(TextTranslationIncomingDto incomingDto);
    Task<LanguageOutgoingDto> DetectLanguageAsync(DetectLanguageIncomingDto incomingDto);
}
