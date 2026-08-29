namespace OnlineShop.Db.Helpers
{
    public static class CorrelationIdGenerator
    {
        private static readonly string Encode32Chars = "0123456789ABCDEFGHIJKLMNOPQRSTUV";

        private static long _lastId = Environment.TickCount64; 
        public static string GetNextId()
        {
            long id = Interlocked.Increment(ref _lastId);
            return GenerateId(id);
        } 
        private static string GenerateId(long id)
        { 
            Span<char> buffer =
            [
                Encode32Chars[(int)((id >> 60) & 31)],
                Encode32Chars[(int)((id >> 55) & 31)],
                Encode32Chars[(int)((id >> 50) & 31)],
                Encode32Chars[(int)((id >> 45) & 31)],
                Encode32Chars[(int)((id >> 40) & 31)],
                Encode32Chars[(int)((id >> 35) & 31)],
                Encode32Chars[(int)((id >> 30) & 31)],
                Encode32Chars[(int)((id >> 25) & 31)],
                Encode32Chars[(int)((id >> 20) & 31)],
                Encode32Chars[(int)((id >> 15) & 31)],
                Encode32Chars[(int)((id >> 10) & 31)],
                Encode32Chars[(int)((id >> 5) & 31)],
                Encode32Chars[(int)(id & 31)],
            ];
            return buffer.ToString(); 
        }
    }
}  