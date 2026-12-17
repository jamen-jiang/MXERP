using System;
using System.Collections.Generic;
using System.Text;

namespace MXERP.Application.Summarys
{
    public class StoreContactSummary
    {
        /// <summary>
        /// 门店联系人
        /// </summary>
        public StoreContact StoreContact { get; set; } = default!;
        /// <summary>
        /// 公司
        /// </summary>
        public Company Company { get; set; } = default!;
    }
}