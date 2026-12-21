using Fcg.Catalog.Domain._Shared.Exceptions;
using Fcg.Catalog.Domain.Reviews;

namespace Fcg.Catalog.UnitTests.Domain.Reviews;

public class GameReviewTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Create_DeveLancarExcecao_QuandoNotaForaDoIntervalo(int rating)
    {
        var act = () => GameReview.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), "Ana", rating, null, null);

        act.Should().Throw<BusinessException>();
    }

    [Fact]
    public void Create_DeveAceitarSemComentarioESemTags()
    {
        var model = GameReview.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), null, 1, " ", null).PersistenceModel;

        model.Comment.Should().BeNull();
        model.Tags.Should().BeEmpty();
        model.UserName.Should().BeEmpty();
    }
}
