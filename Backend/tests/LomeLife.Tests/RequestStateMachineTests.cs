using LomeLife.Domain;
using LomeLife.Domain.Entities;

namespace LomeLife.Tests;

/// <summary>Tests unitaires de la machine à états des demandes (CDC §6.1).</summary>
public class RequestStateMachineTests
{
    private static Request InState(RequestState state) => new() { State = state };

    [Theory]
    [InlineData(RequestState.PUBLISHED, RequestState.DIFFUSED, true)]
    [InlineData(RequestState.PUBLISHED, RequestState.NEGOTIATING, true)]
    [InlineData(RequestState.PUBLISHED, RequestState.CANCELLED, true)]
    [InlineData(RequestState.DIFFUSED, RequestState.NEGOTIATING, true)]
    [InlineData(RequestState.NEGOTIATING, RequestState.RESERVED, true)]
    [InlineData(RequestState.NEGOTIATING, RequestState.DIFFUSED, true)]
    [InlineData(RequestState.RESERVED, RequestState.IN_PROGRESS, true)]
    [InlineData(RequestState.RESERVED, RequestState.CANCELLED, true)]
    [InlineData(RequestState.IN_PROGRESS, RequestState.COMPLETED, true)]
    [InlineData(RequestState.COMPLETED, RequestState.PAID, true)]
    [InlineData(RequestState.PAID, RequestState.RATED, true)]
    [InlineData(RequestState.IN_PROGRESS, RequestState.DISPUTED, true)]
    [InlineData(RequestState.COMPLETED, RequestState.DISPUTED, true)]
    [InlineData(RequestState.DISPUTED, RequestState.PAID, true)]
    [InlineData(RequestState.DISPUTED, RequestState.CANCELLED, true)]
    // Interdits
    [InlineData(RequestState.PUBLISHED, RequestState.PAID, false)]
    [InlineData(RequestState.PUBLISHED, RequestState.IN_PROGRESS, false)]
    [InlineData(RequestState.DIFFUSED, RequestState.RESERVED, false)]
    [InlineData(RequestState.NEGOTIATING, RequestState.IN_PROGRESS, false)]
    [InlineData(RequestState.RESERVED, RequestState.COMPLETED, false)]
    [InlineData(RequestState.IN_PROGRESS, RequestState.PAID, false)]
    [InlineData(RequestState.COMPLETED, RequestState.RATED, false)]
    [InlineData(RequestState.CANCELLED, RequestState.PUBLISHED, false)]
    [InlineData(RequestState.RATED, RequestState.PAID, false)]
    public void Transitions(RequestState from, RequestState to, bool expected)
    {
        Assert.Equal(expected, RequestStateMachine.CanTransition(from, to));
    }

    [Fact]
    public void Transition_UpdatesState()
    {
        var r = InState(RequestState.PUBLISHED);
        RequestStateMachine.Transition(r, RequestState.DIFFUSED);
        Assert.Equal(RequestState.DIFFUSED, r.State);
    }

    [Fact]
    public void Transition_Invalid_Throws()
    {
        var r = InState(RequestState.PUBLISHED);
        var ex = Assert.Throws<LomeLife.Domain.Errors.LomeLifeException>(
            () => RequestStateMachine.Transition(r, RequestState.PAID));
        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("INVALID_STATE_TRANSITION", ex.Code);
        Assert.Equal(RequestState.PUBLISHED, r.State); // état inchangé
    }

    [Fact]
    public void FullHappyPath()
    {
        var r = InState(RequestState.PUBLISHED);
        var path = new[]
        {
            RequestState.DIFFUSED, RequestState.NEGOTIATING, RequestState.RESERVED,
            RequestState.IN_PROGRESS, RequestState.COMPLETED, RequestState.PAID, RequestState.RATED
        };
        foreach (var to in path)
        {
            RequestStateMachine.Transition(r, to);
        }
        Assert.Equal(RequestState.RATED, r.State);
    }
}
