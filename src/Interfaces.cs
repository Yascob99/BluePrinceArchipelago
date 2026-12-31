namespace BluePrinceArchipelago
{
    /// <summary>
    ///     Common start of day behavior.
    /// </summary>
    public interface IStartOfDay
    {
        /// <summary>
        ///     Handles the start of day initialization. 
        /// </summary>
        public void StartOfDay();
    }

    /// <summary>
    ///     Common end of day behavior.
    /// </summary>
    public interface IEndOfDay
    {
        /// <summary>
        ///     Handles the end of day. 
        /// </summary>
        public void EndOfDay();
    }
}