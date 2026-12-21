using Fcg.Catalog.Domain.Reviews;
using FluentValidation;

namespace Fcg.Catalog.Application.Reviews.SubmitReview;

internal sealed class SubmitReviewCommandValidator : AbstractValidator<SubmitReviewCommand>
{
    public const int CommentMaxLength = 1000;
    public const int MaxTags = 10;
    public const int TagMaxLength = 30;

    public SubmitReviewCommandValidator()
    {
        RuleFor(command => command.Rating).InclusiveBetween(GameReview.MinRating, GameReview.MaxRating);
        RuleFor(command => command.Comment).MaximumLength(CommentMaxLength);
        RuleFor(command => command.Tags).Must(tags => tags is null || tags.Count <= MaxTags);
        RuleForEach(command => command.Tags).MaximumLength(TagMaxLength);
    }
}
