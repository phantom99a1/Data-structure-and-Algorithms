namespace Check_If_String_Is_a_Prefix_of_Array
{
    public class Solution
    {
        public bool IsPrefixString(string s, string[] words)
        {
            int sptr = 0, ssize = s.Length, wsize = words.Length;

            for (int i = 0; i < wsize; i++)
            {
                string word = words[i];
                for (int j = 0; j < word.Length; j++)
                {
                    if (sptr >= ssize || s[sptr] != word[j])
                        return false;
                    sptr++;
                }
                if (sptr == ssize)
                    return true;
            }

            return false;
        }
    }
}
