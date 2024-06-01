using Domain.Entities;

namespace Application.DTOs.Incoming;

public class PhraseIncomingDto
{
    public string Text { get; set; }
    public string Translation { get; set; }
    public Guid PhraseTypeId { get; set; }
    public Guid MemorisationStatusId { get; set; }
}
