namespace Domain.Entities;

public class Phrase : BaseEntity
{
    public string Text { get; set; }
    public string Translation { get; set; }
    public Guid PhraseTypeId { get; set; }
    public PhraseType PhraseType { get; set; }
    public Guid MemorisationStatusId { get; set; }
    public MemorisationStatus MemorisationStatus { get; set; }
}
