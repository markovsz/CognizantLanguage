using Domain.Enums;

namespace Domain.Abstractions;

public interface ITranslationSourceProperty
{
    TranslationSource TranslationSource { get; set; }
}
