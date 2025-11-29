using Domain.Enums;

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

    public override bool Equals(object obj)
    {
        var memorizedPhrase = obj as MemorizedPhrase;
        return (TranslatedPhraseId == memorizedPhrase.TranslatedPhraseId
                && UserId == memorizedPhrase.UserId);
    }

    private (int min, int max) GetUpdatableRange(MemorisationStage stage)
    {
        var timeDelta = (DateTime.UtcNow - StageTimestamp);
        var hoursInDay = 24;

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
                return (1 * hoursInDay, 2 * hoursInDay);

            case MemorisationStage.SeventhDay:
            case MemorisationStage.FirstWeek:
                //between 7 and 9 days
                return (7 * hoursInDay, 9 * hoursInDay);

            case MemorisationStage.SecondWeek:
            case MemorisationStage.FirstMonth:
            case MemorisationStage.SecondMonth:
                //between 30 and 35 days
                return (30 * hoursInDay, 35 * hoursInDay);

            case MemorisationStage.ThirdMonth:
                //between 183 and 190 days
                return (183 * hoursInDay, 190 * hoursInDay);
        }
        return (-1, -1);
    }

    public MemorizedPhraseState GetPhraseState()
    {
        var timeDelta = (DateTime.UtcNow - StageTimestamp);

        var range = GetUpdatableRange(Stage);
        if (timeDelta.TotalHours < range.min)
            return MemorizedPhraseState.NotUpdatable;
        else if (timeDelta.TotalHours <= range.max)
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
            StageTimestamp = DateTime.UtcNow;
        } 
        else if(state == MemorizedPhraseState.Expired)
        {
            Stage = MemorisationStage.FirstDay;
            StageTimestamp = DateTime.UtcNow;
        }
    }

    public int HoursUntilExpired()
    {
        var range = GetUpdatableRange(Stage);
        var state = GetPhraseState();

        var hoursDelta = (int)(DateTime.UtcNow - StageTimestamp).TotalHours;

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