using DickBot.Core;

namespace DickBot.UseCases;

public interface IDickService
{
    int GenerateSize();
    int GetMemberPosition(int dickSize, IReadOnlyList<UserEntity> array);
}