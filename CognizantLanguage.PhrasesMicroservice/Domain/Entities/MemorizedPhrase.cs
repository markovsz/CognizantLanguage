using Domain.Enums;
using System.Transactions;

namespace Domain.Entities;

/**
 * TranslatedPhrase have to be based on PhraseId
 * **/

public class MemorizedPhrase : BaseEntity
{
    public Guid PhraseId { get; set; }
    public Phrase Phrase { get; set; }

    public Guid TranslatedPhraseId { get; set; }
    public TranslatedPhrase TranslatedPhrase { get; set; }

    public Guid TranslatedContextPhraseId { get; set; }
    public TranslatedPhrase TranslatedContextPhrase { get; set; }

    public MemorisationStage Stage { get; set; }
    public DateTime StageTimestamp { get; set; }

    public Guid UserId { get; set; }
    public string Commentary { get; set; }

    public MemorizedPhrase()
    {
        Stage = MemorisationStage.None;
    }

    public bool IsValidTranslatedPhrase()
    {
        return PhraseId == TranslatedPhrase?.PhraseId;
    }

    public bool Equals(MemorizedPhrase memorizedPhrase)
    {
        return (PhraseId == memorizedPhrase.PhraseId
                && TranslatedPhraseId == memorizedPhrase.TranslatedPhraseId
                && UserId == memorizedPhrase.UserId);
    }

    public MemorizedPhraseState GetPhraseState()
    {
        var timeDelta = (DateTime.Now - StageTimestamp);

        switch (Stage)
        {
            case MemorisationStage.None:
                return MemorizedPhraseState.Updatable;

            case MemorisationStage.FirstDay:
            case MemorisationStage.SecondDay:
            case MemorisationStage.ThirdDay:
            case MemorisationStage.FourthDay:
            case MemorisationStage.FifthDay:
            case MemorisationStage.SixthDay:
                //between 1 and 2 days
                if (1 <= timeDelta.TotalDays)
                    return MemorizedPhraseState.NotUpdatable;
                else if (timeDelta.TotalDays <= 2)
                    return MemorizedPhraseState.Updatable;
                else
                    return MemorizedPhraseState.Expired;

            case MemorisationStage.SeventhDay:
            case MemorisationStage.FirstWeek:
                //between 7 and 9 days
                if (7 <= timeDelta.TotalDays)
                    return MemorizedPhraseState.NotUpdatable;
                else if (timeDelta.TotalDays <= 9)
                    return MemorizedPhraseState.Updatable;
                else
                    return MemorizedPhraseState.Expired;

            case MemorisationStage.SecondWeek:
            case MemorisationStage.FirstMonth:
            case MemorisationStage.SecondMonth:
                //between 30 and 35 days
                if (30 <= timeDelta.TotalDays)
                    return MemorizedPhraseState.NotUpdatable;
                else if (timeDelta.TotalDays <= 35)
                    return MemorizedPhraseState.Updatable;
                else
                    return MemorizedPhraseState.Expired;

            case MemorisationStage.ThirdMonth:
                //between 183 and 190 days
                if (183 <= timeDelta.TotalDays)
                    return MemorizedPhraseState.NotUpdatable;
                else if (timeDelta.TotalDays <= 190)
                    return MemorizedPhraseState.Updatable;
                else
                    return MemorizedPhraseState.Expired;
        }

        return MemorizedPhraseState.NotUpdatable;
    }

    public void UpdateStage()
    {
        var state = GetPhraseState();
        if (state == MemorizedPhraseState.Updatable)
        {
            ++Stage;
            StageTimestamp = DateTime.Now;
        } 
        else if(state == MemorizedPhraseState.Expired)
        {
            Stage = MemorisationStage.FirstDay;
            StageTimestamp = DateTime.Now;
        }
    }
}
