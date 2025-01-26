using Domain.Enums;
using System.Transactions;

namespace Domain.Entities;

/**
 * TranslatedPhrase have to be based on PhraseId
 * **/

public class MemorizedPhrase : BaseEntity
{
    public Guid TranslatedPhraseId { get; set; }
    public TranslatedPhrase TranslatedPhrase { get; set; }

    public Guid TranslatedContextPhraseId { get; set; }
    public TranslatedPhrase TranslatedContextPhrase { get; set; }

    public uint PhraseOffset { get; set; }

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

    public override bool Equals(object obj)
    {
        var memorizedPhrase = obj as MemorizedPhrase;
        return (TranslatedPhraseId == memorizedPhrase.TranslatedPhraseId
                && UserId == memorizedPhrase.UserId);
    }

    private (int min, int max) GetUpdatableRange(MemorisationStage stage)
    {
        var timeDelta = (DateTime.Now - StageTimestamp);

        switch (Stage)
        {
            case MemorisationStage.None:
                return (0, Int32.MaxValue);

            case MemorisationStage.FirstDay:
            case MemorisationStage.SecondDay:
            case MemorisationStage.ThirdDay:
            case MemorisationStage.FourthDay:
            case MemorisationStage.FifthDay:
            case MemorisationStage.SixthDay:
                //between 1 and 2 days
                return (1, 2);

            case MemorisationStage.SeventhDay:
            case MemorisationStage.FirstWeek:
                //between 7 and 9 days
                return (7, 9);

            case MemorisationStage.SecondWeek:
            case MemorisationStage.FirstMonth:
            case MemorisationStage.SecondMonth:
                //between 30 and 35 days
                return (30, 35);

            case MemorisationStage.ThirdMonth:
                //between 183 and 190 days
                return (183, 190);
        }
        return (-1, -1);
    }

    public MemorizedPhraseState GetPhraseState()
    {
        var timeDelta = (DateTime.Now - StageTimestamp);

        var range = GetUpdatableRange(Stage);
        if (timeDelta.TotalDays < range.min)
            return MemorizedPhraseState.NotUpdatable;
        else if (timeDelta.TotalDays <= range.max)
            return MemorizedPhraseState.Updatable;
        else
            return MemorizedPhraseState.Expired;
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

    public int HoursUntilExpired()
    {
        var range = GetUpdatableRange(Stage);
        var state = GetPhraseState();

        var hoursDelta = (DateTime.Now - StageTimestamp).Hours;

        switch (state)
        {
            case MemorizedPhraseState.NotUpdatable:
                return range.min - hoursDelta;

            case MemorizedPhraseState.Updatable:
                return range.max - hoursDelta;

            case MemorizedPhraseState.Expired:
                return 0;
}

        return 0;
    }
}