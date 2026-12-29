namespace NewsArchive.Email
{
    public class EmailOptions
    {
        public const string SectionName = "Email";

        public const string DefaultOutboxFolder = "App_Data/outbox";

        public string FromAddress { get; set; } = "no-reply@meridiannewsfolio.local";

        public string FromName { get; set; } = "The Meridian Newsfolio";

        public string OutboxFolder { get; set; } = DefaultOutboxFolder;
    }
}
