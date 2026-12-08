namespace MXERP.Application.Views
{
    public class UserView
    {
        public User User { get; set; } = default!;
        public IEnumerable<Role> Roles { get; set; } = [];
        public IEnumerable<PostView> PostViews { get; set; } = [];
    }
}