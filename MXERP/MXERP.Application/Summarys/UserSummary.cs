namespace MXERP.Application.Summarys
{
    public class UserSummary
    {
        public User User { get; set; } = default!;
        public IEnumerable<Role> Roles { get; set; } = [];
        public IEnumerable<PostSummary> PostSummarys { get; set; } = [];
    }
}