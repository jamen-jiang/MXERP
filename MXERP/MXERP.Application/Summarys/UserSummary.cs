namespace MXERP.Application.Summarys
{
    public class UserSummary
    {
        /// <summary>
        /// 用户
        /// </summary>
        public User User { get; set; } = default!;
        /// <summary>
        /// 角色列表
        /// </summary>
        public IEnumerable<Role> Roles { get; set; } = [];
        /// <summary>
        /// 岗位汇总列表
        /// </summary>
        public IEnumerable<PostSummary> PostSummarys { get; set; } = [];
    }
}