using FigureProject.Application.Domain;
using Moq;

namespace FigureProject.Tests.Application;

internal static class CanvasRepositoryMock
{
    public static Mock<ICanvasRepository> ForUpdate<TResult>(Canvas canvas)
    {
        var repository = new Mock<ICanvasRepository>(MockBehavior.Strict);
        repository.Setup(r => r.Update(It.IsAny<Func<Canvas, TResult>>()))
            .Returns((Func<Canvas, TResult> action) => canvas.Edit(action));
        return repository;
    }
}
