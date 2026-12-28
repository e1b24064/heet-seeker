namespace HeatSeeker.Notes
{
    /// <summary>館で見つかるメモ1枚の中身。</summary>
    public readonly struct Note
    {
        public readonly string Title;
        /// <summary>いつ、どんな字で書かれたか。</summary>
        public readonly string Date;
        public readonly string Body;

        public Note(string title, string date, string body)
        {
            Title = title;
            Date = date;
            Body = body;
        }
    }
}
