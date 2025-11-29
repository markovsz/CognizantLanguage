using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Extensions;

public static class DomainExtensions
{
    public static Expression<Func<MemorizedPhrase, bool>> ComparePhraseStateExpLambda(MemorizedPhraseState state)
    {
        var phraseParam = Expression.Parameter(typeof(MemorizedPhrase), "phrase");
        var expr = Expression.Equal(
            GetPhraseStateExpression(phraseParam),
            Expression.Constant((int)state)
        );
        return Expression.Lambda<Func<MemorizedPhrase, bool>>(expr, phraseParam);
    }

    public static Expression GetPhraseStateExpression(Expression phraseParam)
    {
        
        var phraseStageTsProp = Expression.Property(phraseParam, "StageTimestamp");
        var phraseStageProp = Expression.Property(phraseParam, "Stage");
        var phraseStagePropCastInt = Expression.Convert(phraseStageProp, typeof(int));

        var dbFuncs = typeof(SqlServerDbFunctionsExtensions).GetMethods();
        var dbFunc = typeof(SqlServerDbFunctionsExtensions).GetMethods().Where(e => e.Name == "DateDiffHour").ToList();

        var dateDiffHourFunc = typeof(SqlServerDbFunctionsExtensions).GetMethod("DateDiffHour", new Type[] { typeof(DbFunctions), typeof(DateTime), typeof(DateTime) });

        var timeDelta = Expression.Call(null,
            dateDiffHourFunc,
            Expression.Constant(EF.Functions),
            phraseStageTsProp,
            Expression.Constant(DateTime.UtcNow)
        );

        
        var exprf = (int min, int max) => Expression.Condition(
            Expression.LessThanOrEqual(Expression.Constant(min, typeof(Int32)), timeDelta),
            Expression.Condition(
                Expression.LessThanOrEqual(timeDelta, Expression.Constant(max, typeof(Int32))),
                Expression.Constant((int)MemorizedPhraseState.Updatable),
                Expression.Constant((int)MemorizedPhraseState.Expired)
            ),
            Expression.Constant((int)MemorizedPhraseState.NotUpdatable)
        );

        var hoursInDay = 24;

        var cases = new[]
        {
            (exprf(1 * hoursInDay, 2 * hoursInDay), Expression.Constant((int)MemorisationStage.FirstDay)),
            (exprf(1 * hoursInDay, 2 * hoursInDay), Expression.Constant((int)MemorisationStage.SecondDay)),
            (exprf(1 * hoursInDay, 2 * hoursInDay), Expression.Constant((int)MemorisationStage.ThirdDay)),
            (exprf(1 * hoursInDay, 2 * hoursInDay), Expression.Constant((int)MemorisationStage.FourthDay)),
            (exprf(1 * hoursInDay, 2 * hoursInDay), Expression.Constant((int)MemorisationStage.FifthDay)),
            (exprf(1 * hoursInDay, 2 * hoursInDay), Expression.Constant((int)MemorisationStage.SixthDay)),
            (exprf(1 * hoursInDay, 2 * hoursInDay), Expression.Constant((int)MemorisationStage.SeventhDay)),
            (exprf(7 * hoursInDay, 9 * hoursInDay), Expression.Constant((int)MemorisationStage.FirstWeek)),
            (exprf(7 * hoursInDay, 9 * hoursInDay), Expression.Constant((int)MemorisationStage.SecondWeek)),
        };

        Expression expr = Expression.Constant((int)MemorizedPhraseState.NotUpdatable);

        for(int i = cases.Length - 1; i >= 0; --i)
        {
            expr = Expression.Condition(
                Expression.Equal(cases[i].Item2, phraseStagePropCastInt),
                cases[i].Item1,
                expr
            );
        }

        return expr;
    }
}