using Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Reddit;
using System.Text.RegularExpressions;

namespace Infrastructure.Services;

public class RedditApiService : IRedditApiService
{
    private readonly RedditClient _redditClient;

	public RedditApiService(IConfiguration config)
	{
        var accessToken = config
            .GetSection("ApiCredentials")
            .GetSection("Reddit")
            .GetSection("AccessToken").Value;
        var refreshToken = config
            .GetSection("ApiCredentials")
            .GetSection("Reddit")
            .GetSection("RefreshToken").Value;
        _redditClient = new RedditClient(accessToken: accessToken, refreshToken: refreshToken);
	}

    public async Task<string> GetPostContentAsync(string url)
    {
        var redditUrlRegex = @"^http(?:s)?://(?:www\.)?(?:[\w-]+?\.)?reddit.com(/r/|/user/)?(?(1)([\w:\.]{2,21}))
            (/comments/)?(?(3)(\w{5,9})(?:/[\w%\\\\-]+)?)?(?(4)/(\w{3,9}))?/?(\?)?(?(6)(\S+))?(\#)?(?(8)(\S+))?$";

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
