namespace DickBot.Core;

public static class ArrayExtensions
{
    public static int BinarySearchDescUserEntity(this IReadOnlyList<UserEntity> array, int target)
    {
        int left = 0;
        int right = array.Count - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (array[mid].DickSize == target)
                return mid;
            else if (array[mid].DickSize > target)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }
}
