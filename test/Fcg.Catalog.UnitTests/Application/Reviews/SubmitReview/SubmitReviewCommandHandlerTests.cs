using Fcg.Catalog.Application._Shared.Exceptions;
using Fcg.Catalog.Application._Shared.Security;
using Fcg.Catalog.Application.Reviews;
using Fcg.Catalog.Application.Reviews.SubmitReview;
using Fcg.Catalog.Domain.Games;
using Fcg.Catalog.Domain.Library;
using Fcg.Catalog.Domain.Reviews;
using Fcg.Catalog.UnitTests._Fixtures;
using Moq;

namespace Fcg.Catalog.UnitTests.Application.Reviews.SubmitReview;

public class SubmitReviewCommandHandlerTests
{
    private readonly Mock<IGameRepository> _games = new();
    private readonly Mock<ILibraryRepository> _library = new();
    private readonly Mock<IGameReviewRepository> _reviews = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly Guid _userId = Guid.CreateVersion7();
    private readonly Game _game = TestData.Game();

    public SubmitReviewCommandHandlerTests()
    {
        _currentUser.SetupGet(user => user.UserId).Returns(_userId);
        _currentUser.SetupGet(user => user.Name).Returns("Ana");
        _games.Setup(r => r.GetByIdAsync(_game.Id(), It.IsAny<CancellationToken>())).ReturnsAsync(_game);
        _library.Setup(r => r.ExistsAsync(_userId, _game.Id(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _reviews.Setup(r => r.SaveAsync(It.IsAny<GameReview>(), It.IsAny<CancellationToken>())).ReturnsAsync((GameReview review, CancellationToken _) => review);
    }

    private Task<GameReviewResponse> Handle(Guid? gameId = null)
        => new SubmitReviewCommandHandler(_games.Object, _library.Object, _reviews.Object, _currentUser.Object, new GameReviewResponseParser())
            .Handle(new SubmitReviewCommand(gameId ?? _game.Id(), 5, " Excelente ", ["Coop", " coop", ""]), CancellationToken.None);

    [Fact]
    public async Task Handle_DeveSalvarAvaliacao_QuandoJogoNaBiblioteca()
    {
        var response = await Handle();

        response.GameId.Should().Be(_game.Id());
        response.UserName.Should().Be("Ana");
        response.Rating.Should().Be(5);
        response.Comment.Should().Be("Excelente");
        response.Tags.Should().Equal("coop");
    }

    [Fact]
    public async Task Handle_DeveLancarProibido_QuandoJogoForaDaBiblioteca()
    {
        _library.Setup(r => r.ExistsAsync(_userId, _game.Id(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await FluentActions.Awaiting(() => Handle()).Should().ThrowAsync<ForbiddenException>();
        _reviews.Verify(r => r.SaveAsync(It.IsAny<GameReview>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DeveLancarNaoEncontrado_QuandoJogoInexistente()
        => await FluentActions.Awaiting(() => Handle(Guid.CreateVersion7())).Should().ThrowAsync<NotFoundException>();

    [Fact]
    public async Task Handle_DeveLancarNaoAutorizado_QuandoSemUsuario()
    {
        _currentUser.SetupGet(user => user.UserId).Returns((Guid?)null);

        await FluentActions.Awaiting(() => Handle()).Should().ThrowAsync<UnauthorizedException>();
    }
}
