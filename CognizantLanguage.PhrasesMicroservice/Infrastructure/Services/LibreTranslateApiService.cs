using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Models.LibreTranslate;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Infrastructure.Services;

public class LibreTranslateApiService : ILibreTranslateApiService
{
    private IHttpClientFactory _httpClientFactory;
    private ILanguagesRepository _languagesRepository;
    private IMapper _mapper;

    public LibreTranslateApiService(
        IHttpClientFactory httpClientFactory, 
        ILanguagesRepository languagesRepository,
        IMapper mapper)
    {
        _httpClientFactory = httpClientFactory;
        _languagesRepository = languagesRepository;
        _mapper = mapper;
    }

    //take a look at an idea, that you can put that specific DTO into this class as private one

    public async Task<TextTranslationOutgoingDto> TranslateAsync(TextTranslationIncomingDto incomingDto)
    {
        var httpClient = _httpClientFactory.CreateClient("libretranslate-api");

        var translateTextDto = new TranslateIncomingDto();
        translateTextDto.q = incomingDto.Text;
        translateTextDto.format = "text";
        translateTextDto.source = incomingDto.SourceLanguage;
        translateTextDto.target = incomingDto.TargetLanguage;
        translateTextDto.alternatives = 3;
        translateTextDto.api_key = "";

        var requestMessage = new HttpRequestMessage(HttpMethod.Post, "translate");
        var serializedRequestBody = JsonSerializer.Serialize(translateTextDto);
        requestMessage.Content = new StringContent(serializedRequestBody);
        requestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        var responseMessage = await httpClient.SendAsync(requestMessage);
        if (!responseMessage.IsSuccessStatusCode)
            throw new InvalidOperationException(responseMessage.ReasonPhrase ?? "");

        var response = await responseMessage.Content.ReadAsStringAsync();

        var deserializedResponseBody = JsonSerializer.Deserialize<TranslateOutgoingDto>(response);

        Language language;
        if(deserializedResponseBody.detectedLanguage is null)
            language = await _languagesRepository.GetByShortNameAsync(incomingDto.SourceLanguage, false);
        else
            language = await _languagesRepository.GetByShortNameAsync(deserializedResponseBody.detectedLanguage.language, false);

        var languageDto = _mapper.Map<LanguageOutgoingDto>(language);

        var responseDto = new TextTranslationOutgoingDto();

        responseDto.TranslatedText = deserializedResponseBody.translatedText;
        responseDto.SourceLanguage = languageDto;

        return responseDto;
    }

    public async Task<LanguageOutgoingDto> DetectLanguageAsync(DetectLanguageIncomingDto incomingDto)
    {
        var httpClient = _httpClientFactory.CreateClient("libretranslate-api");

        var detectLanguageDto = new DetectLanguageLibreTranslateIncomingDto();
        detectLanguageDto.q = incomingDto.Text;

        var requestMessage = new HttpRequestMessage(HttpMethod.Post, "detect");
        var serializedRequestBody = JsonSerializer.Serialize(detectLanguageDto);
        requestMessage.Content = new StringContent(serializedRequestBody);
        requestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        var responseMessage = await httpClient.SendAsync(requestMessage);
        if (!responseMessage.IsSuccessStatusCode)
            throw new InvalidOperationException(responseMessage.ReasonPhrase ?? "");

        var response = await responseMessage.Content.ReadAsStringAsync();

        var deserializedResponseBody = JsonSerializer.Deserialize<IEnumerable<DetectedLanguageOutgoingDto>>(response);

        var detectedLanguage = deserializedResponseBody.FirstOrDefault();

        var language = await _languagesRepository.GetByShortNameAsync(detectedLanguage.language, false);

        var languageDto = _mapper.Map<LanguageOutgoingDto>(language);

        return languageDto;
    }
}
