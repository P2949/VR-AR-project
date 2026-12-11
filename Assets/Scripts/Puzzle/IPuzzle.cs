using System;

public interface IPuzzle
{
    bool IsSolved { get; }

    bool IsAvailable { get; }

    event Action<IPuzzle> Solved;

    void SetAvailable(bool available);
}
