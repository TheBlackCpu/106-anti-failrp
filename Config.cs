namespace _106corrosion
{
    public class Config
    {
        public bool IsEnabled { get; set; } = true; //this does not work shit
        
        //check time, IMPORTANT FOR PERFORMANCE
        //public float CheckTime = 0.5f; //not used anymore
        
        //distance from 106
        public float Distance = 0.65f;
        
        //effect duration in seconds
        public float Duration = 6f;
    }
}