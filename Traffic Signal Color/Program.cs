namespace Traffic_Signal_Color
{
    public class Solution
    {
        public string TrafficSignal(int timer)
            => timer > 29 && timer < 91 ? timer == 30 ? "Orange" : "Red" : timer == 0 ? "Green" : "Invalid";
    }
}
