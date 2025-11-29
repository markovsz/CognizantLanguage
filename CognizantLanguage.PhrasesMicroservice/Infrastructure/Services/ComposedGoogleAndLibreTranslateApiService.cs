using Application.Abstractions;
using Application.DTOs.Incoming;
using Application.DTOs.Outgoing;
using AutoMapper;
using Domain.Abstractions;
using Domain.Exceptions;
using Infrastructure.Models.GoogleTranslator;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Web;

namespace Infrastructure.Services;


public class ComposedGoogleAndLibreTranslateApiService : IComposedGoogleAndLibreTranslateApiService
{
    private ILibreTranslateApiService _libreTranslateApiService;
    private IHttpClientFactory _httpClientFactory;
    private ILanguagesRepository _languagesRepository;
    private IMapper _mapper;

    public ComposedGoogleAndLibreTranslateApiService(
        ILibreTranslateApiService libreTranslateApiService,
        IHttpClientFactory httpClientFactory, 
        ILanguagesRepository languagesRepository,
        IMapper mapper)
    {
        _libreTranslateApiService = libreTranslateApiService;
        _httpClientFactory = httpClientFactory;
        _languagesRepository = languagesRepository;
        _mapper = mapper;
    }

    //take a look at an idea, that you can put that specific DTO into this class as private one

    public async Task<TextTranslationOutgoingDto> TranslateAsync(TextTranslationIncomingDto incomingDto)
    {
        var httpClient = _httpClientFactory.CreateClient("google-translate-api");

        var translateTextDto = new TranslateIncomingDto();
        translateTextDto.text = incomingDto.Text;
        translateTextDto.source_lang = incomingDto.SourceLanguage;
        translateTextDto.target_lang = incomingDto.TargetLanguage;

        var requestMessage = new HttpRequestMessage(HttpMethod.Post, "");
        var serializedRequestBody = JsonSerializer.Serialize(translateTextDto);
        var deserializedRequestBody = JsonSerializer.Deserialize<IDictionary<string, string>>(serializedRequestBody);

        requestMessage.Content = new FormUrlEncodedContent(deserializedRequestBody);
        requestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

        var responseMessage = await httpClient.SendAsync(requestMessage);
        if (responseMessage.StatusCode == HttpStatusCode.BadRequest)
            throw new InvalidOperationException(responseMessage.ReasonPhrase ?? "translation failed");
        else if (responseMessage.StatusCode >= HttpStatusCode.InternalServerError)
            throw new Exception();

        var response = await responseMessage.Content.ReadAsStringAsync();

        var deserializedResponseBody = JsonSerializer.Deserialize<TranslateOutgoingDto>(response);

        var language = await _languagesRepository.GetByShortNameAsync(incomingDto.SourceLanguage, false);
        if (language is null)
            throw new InvalidOperationException("language not found");

        if (deserializedResponseBody.status.Equals("error"))
            throw new Exception(deserializedResponseBody.message);
        
        var languageDto = _mapper.Map<LanguageOutgoingDto>(language);

        var responseDto = new TextTranslationOutgoingDto();
        responseDto.TranslatedText = deserializedResponseBody.translatedText;
        responseDto.SourceLanguage = languageDto;

        return responseDto;
    }

    public async Task<LanguageOutgoingDto> DetectLanguageAsync(DetectLanguageIncomingDto incomingDto)
    {
        return await _libreTranslateApiService.DetectLanguageAsync(incomingDto);
    }
}