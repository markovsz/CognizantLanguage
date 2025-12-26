using Domain.Models;

namespace Application.DTOs.Outgoing;

public class TranslatedPhrasesListOutgoingDto : PaginatedListModel<TranslatedPhraseOutgoingDto>
{
    public TranslatedPhrasesListOutgoingDto() { }
}
