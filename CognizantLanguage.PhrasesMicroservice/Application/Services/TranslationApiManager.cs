using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Services;

public class TranslationApiManager : ITranslationApiManager
{
    private ILibreTranslateApiService _libreTranslateApiService;
    private IComposedGoogleAndLibreTranslateApiService _composedGoogleLibreTranslateService;

    public TranslationApiManager(
        ILibreTranslateApiService libreTranslateApiService,
        IComposedGoogleAndLibreTranslateApiService composedGoogleLibreTranslateService)
    {
        _libreTranslateApiService = libreTranslateApiService;
        _composedGoogleLibreTranslateService = composedGoogleLibreTranslateService;
    }

    public async Task<TextTranslationOutgoingDto> TranslateAsync(TextTranslationIncomingDto incomingDto)
    {
        TranslationSource translationSource;
        if (!Enum.TryParse(incomingDto.TranslationSource, true, out translationSource))
            throw new BadRequestException();

        TextTranslationOutgoingDto outgoingDto = null;
        switch (translationSource)
        {
            case TranslationSource.LibreTranslate:
                outgoingDto = await _libreTranslateApiService.TranslateAsync(incomingDto);
                break;
            case TranslationSource.ComposedGoogleAndLibreTranslate:
                outgoingDto = await _composedGoogleLibreTranslateService.TranslateAsync(incomingDto);
                break;
        }

        return outgoingDto;
    }

    public async Task<LanguageOutgoingDto> DetectLanguageAsync(DetectLanguageIncomingDto incomingDto)
    {
        TranslationSource translationSource;
        if (!Enum.TryParse(incomingDto.TranslationSource, true, out translationSource))
            throw new BadRequestException();

        LanguageOutgoingDto outgoingDto = null;
        switch (translationSource)
        {
            case TranslationSource.LibreTranslate:
            case TranslationSource.ComposedGoogleAndLibreTranslate:
                outgoingDto = await _libreTranslateApiService.DetectLanguageAsync(incomingDto);
                break;
        }

        return outgoingDto;
    }
}
