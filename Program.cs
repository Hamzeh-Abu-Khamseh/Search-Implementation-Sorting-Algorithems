using System;


class LinearSearchExample
{
    static int LinearSearch(int[] arr,int target)
    {
        for(int i=0;i<arr.Length; i++)
        {
            if(arr[i] == target)
            {
                return i; // Return the element if found
            }
        }
        return -1; // Return -1 if target is not found
    }

    static int BinarySearch(int[]arr,int Target)
    {
        int start = 0, end = arr.Length - 1;

        while(start<=end)
        {
            int middle= start + (end - start) / 2;

            if (arr[middle] == Target)
                return middle;

            if (arr[middle] < Target)
                start = middle + 1;

            else
                end = middle - 1;
        }
        return -1; // Return -1 if target is not found

    }
    static void SelectionSortAsc(int[] arr)
    {
        int n = arr.Length;

        // One by one move boundary of unsorted subarray
        for (int i = 0; i < n - 1; i++)
        {
            // Find the minimum element in unsorted array
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
                if (arr[j] < arr[minIndex])
                    minIndex = j;

            // Swap the found minimum element with the first element
            int temp = arr[minIndex];
            arr[minIndex] = arr[i];
            arr[i] = temp;
        }
    }
    static void InsertionSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 1; i < n; ++i)
        {
            int key = arr[i];
            int j = i - 1;

            // Move elements of arr[0..i-1], that are greater than key,
            // to one position ahead of their current position
            while (j >= 0 && arr[j] > key)
            {
                arr[j + 1] = arr[j];
                j = j - 1;
            }
            arr[j + 1] = key;
        }
    }
    static void Main(string[] args)
    {
        int[]arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        int target = 20;
        int result=BinarySearch(arr,target);

        if(result != -1)
        {
            Console.WriteLine($"Element found at index: {result}");
        }
        else
        {
            Console.WriteLine("Element not found in the array.");
        }
    }
}