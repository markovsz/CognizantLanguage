namespace Application.Abstractions;

public interface IReadPostContent
{
    Task<string> GetPostContentAsync(string url);
}
