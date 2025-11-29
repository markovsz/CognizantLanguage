using Domain.Models;

namespace Application.DTOs.Outgoing;

public class MemorizedPhrasesListOutgoingDto : PaginatedListModel<MemorizedPhraseOutgoingDto>
{
    public MemorizedPhrasesListOutgoingDto() { }
}
