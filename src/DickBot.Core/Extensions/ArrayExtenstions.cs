using System.Runtime.CompilerServices;

namespace DickBot.Core;

public static class ArrayExtenstions
{
    public static int BinarySearchDescUserEntity(this UserEntity[] array, int target)
    {
        int left = 0;
        int right = array.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (array[mid].DickSize == target)
                return mid;
            else if (array[mid].DickSize > target) // Убывающий порядок: если текущий > цели, идём вправо
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1; // Не найдено
    }
}
