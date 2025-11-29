using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;

namespace Application.Abstractions;

public interface ITranslationApiManager
{
    Task<TextTranslationOutgoingDto> TranslateAsync(TextTranslationIncomingDto incomingDto);
    Task<LanguageOutgoingDto> DetectLanguageAsync(DetectLanguageIncomingDto incomingDto);
}
    