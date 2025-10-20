using Application.Abstractions;
using Infrastructure.Models;
using Microsoft.Extensions.Options;
using Reddit;
using System.Text.RegularExpressions;

namespace Infrastructure.Services;

public class RedditApiService : IRedditApiService
{
    private readonly RedditClient _redditClient;

	public RedditApiService(IOptions<AuthTokensPair> tokensPair)
	{
        
        _redditClient = new RedditClient(accessToken: tokensPair.Value.AccessToken, refreshToken: tokensPair.Value.RefreshToken);
    }

    public async Task<string> GetPostContentAsync(string url)
    {
        var redditUrlRegex = @"^http(?:s)?://(?:www\.)?(?:[\w-]+?\.)?reddit.com(/r/|/user/)?(?(1)([\w:\.]{2,21}))(/comments/)?(?(3)(\w{5,9})(?:/[\w%\\\\-]+)?)?(?(4)/(\w{3,9}))?/?(\?)?(?(6)(\S+))?(\#)?(?(8)(\S+))?$";

        if (!Regex.IsMatch(url, redditUrlRegex))
            throw new ArgumentException("doesn't seem to be a reddit url");

        var splittedUrl = url.Split('/');

        var subreddit = splittedUrl[4];
        var postId = "t3_" + splittedUrl[6];

        var post = _redditClient.Subreddit(subreddit).Post(postId).Info();
        var postText = post.Listing.SelfText;
        return postText;
    }
}
