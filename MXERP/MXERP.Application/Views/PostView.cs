namespace MXERP.Application.Views
{
    public class PostView
    {
        /// <summary>
        /// 岗位
        /// </summary>
        public Post Post { get; set; } = default!;

        /// <summary>
        /// 部门视图
        /// </summary>
        public DepartmentView DepartmentView { get; set; } = default!;

        /// <summary>
        /// 职级
        /// </summary>
        public Rank Rank { get; set; } = default!;

        /// <summary>
        /// 角色列表
        /// </summary>
        public IEnumerable<Role> Roles { get; set; } = [];
    }
}