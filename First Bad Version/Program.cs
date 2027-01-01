namespace First_Bad_Version
{
    /* The isBadVersion API is defined in the parent class VersionControl.
      bool IsBadVersion(int version); */

    public class Solution : VersionControl
    {
        public int FirstBadVersion(int n)
        {
            // Binary search
            long start = 0, end = n;
            long mid = (start + end) / 2;

            while (IsBadVersion((int)mid) == false)
            {
                // If version is not bad, move to the right
                start = mid + 1;
                mid = (start + end) / 2;
            }

            // We found a bad version. Now move left
            Console.WriteLine("mid: " + mid);

            for (int i = (int)mid; i >= 0; i--)
            {
                if (IsBadVersion(i) == false)
                    return i + 1;
            }

            return 0;
        }
    }
}
