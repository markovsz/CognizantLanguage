namespace Domain.Entities;

public class Phrase : BaseEntity
{
    public string Text { get; set; }

    public IEnumerable<TranslatedPhrase> TranslatedPhrases { get; set; }

    public override bool Equals(object obj)
    {
        var phrase = obj as Phrase;
        return Text == phrase.Text;
    }
}
