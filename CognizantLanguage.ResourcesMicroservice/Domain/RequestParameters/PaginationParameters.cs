namespace Domain.RequestParameters;

public class PaginationParameters
{
	public PaginationParameters(int size = 10)
	{
		Size = size;
	}

	public int Page { get; set; }
	public int Size { get; set; }
}
