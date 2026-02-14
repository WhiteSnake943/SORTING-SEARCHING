class Program
{
    static void Main()
    {
        const int size = 100;
        int[] array = new int[size];
        Random rand = new Random();

        // Заполняем массив случайными числами
        for (int i = 0; i < size; i++)
        {
            array[i] = rand.Next(0, 100);
        }

        Console.WriteLine("Массив из 100 случайных чисел:");
        PrintArray(array);

        // Сортировка пузырьком
        int[] bubbleSortArray = (int[])array.Clone();
        int bubbleIter = BubbleSort(bubbleSortArray);
        Console.WriteLine($"\nМассив после пузырьковой сортировки: {string.Join(", ", bubbleSortArray[..100])}");
        // Сортировка выбором
        int[] selectionSortArray = (int[])array.Clone();
        int selectionIter = SelectionSort(selectionSortArray);
        Console.WriteLine($"\nМассив после сортировки выбором: {string.Join(", ", selectionSortArray[..100])}");
        // Быстрая сортировка
        int[] quickSortArray = (int[])array.Clone();
        int quickIter = QuickSort(quickSortArray, 0, quickSortArray.Length - 1);
        Console.WriteLine($"\nМассив после быстрой сортировки: {string.Join(", ", quickSortArray[..100])}");

        int searchElement = array[rand.Next(0, size)]; // случайный элемент из массива для поиска
        Console.WriteLine($"\nИщем элемент: {searchElement}");

        int binaryRecursIterations = 0;
        int index = BinarySearchRecursive(quickSortArray, searchElement, 0, quickSortArray.Length - 1, ref binaryRecursIterations);

        if (index != -1) Console.WriteLine($"\nДихотомический рекурсивный поиск: элемент найден по индексу {index}");
        else
            Console.WriteLine($"\nДихотомический рекурсивный поиск: элемент не найден");
    }

    static void PrintArray(int[] arr)
    {
        for (int i = 0; i < Math.Min(arr.Length, 100); i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }

    static int BubbleSort(int[] arr)
    {
        int iterations = 0;
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                iterations++;
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
        return iterations;
    }

    static int SelectionSort(int[] arr)
    {
        int iterations = 0;
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIdx = i;
            for (int j = i + 1; j < n; j++)
            {
                iterations++;
                if (arr[j] < arr[minIdx])
                {
                    minIdx = j;
                }
            }
            // обмен
            int temp = arr[minIdx];
            arr[minIdx] = arr[i];
            arr[i] = temp;
        }
        return iterations;
    }

    static int QuickSort(int[] arr, int left, int right)
    {
        int iterations = 0;
        QuickSortRecursive(arr, left, right, ref iterations);
        return iterations;
    }

    static void QuickSortRecursive(int[] arr, int left, int right, ref int iterations)
    {
        if (left >= right) return;
        int pivotIndex = Partition(arr, left, right, ref iterations);
        QuickSortRecursive(arr, left, pivotIndex - 1, ref iterations);
        QuickSortRecursive(arr, pivotIndex + 1, right, ref iterations);
    }

    static int Partition(int[] arr, int left, int right, ref int iterations)
    {
        int pivot = arr[right];
        int i = left - 1;
        for (int j = left; j < right; j++)
        {
            iterations++;
            if (arr[j] <= pivot)
            {
                i++;
                int temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }
        }
        int temp1 = arr[i + 1];
        arr[i + 1] = arr[right];
        arr[right] = temp1;
        return i + 1;
    }

    static int BinarySearchRecursive(int[] arr, int target, int left, int right, ref int iterations)
    {
        if (left > right)
            return -1; // элемент не найден

        iterations++;
        int mid = left + (right - left) / 2;

        if (arr[mid] == target)
            return mid; // возвращает индекс найденного элемента
        else if (arr[mid] > target)
            return BinarySearchRecursive(arr, target, left, mid - 1, ref iterations);
        else
            return BinarySearchRecursive(arr, target, mid + 1, right, ref iterations);
    }
}

