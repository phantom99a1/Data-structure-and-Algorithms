namespace Resulting_String_After_Adjacent_Removals
{
    public class Solution
    {
        public string ResultingString(string s)
        {
            var stack = new System.Text.StringBuilder();

            foreach (char currentCharacter in s)
            {
                if (stack.Length > 0)
                {
                    char topCharacter = stack[stack.Length - 1];
                    int difference = currentCharacter - topCharacter;
                    bool areConsecutive =
                        difference == 1 || difference == -1 ||
                        difference == 25 || difference == -25;

                    if (areConsecutive)
                    {
                        stack.Length--;
                        continue;
                    }
                }

                stack.Append(currentCharacter);
            }

            return stack.ToString();
        }
    }
}
