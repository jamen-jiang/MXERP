namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 外部出库单视图(扁平只读模型): 主表字段全部摊平, 关联门店/公司/销售产品/产品/供应商只用标量列
    /// </summary>
    public class ExternalLeaveStockOrderSummary
    {
        /// <summary>
        /// 外部出库单Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 外部出库单号
        /// </summary>
        public string Number { get; set; } = string.Empty;
        /// <summary>
        /// 产品类型
        /// </summary>
        public string ProductType { get; set; } = string.Empty;
        /// <summary>
        /// 门店Id
        /// </summary>
        public long StoreId { get; set; }
        /// <summary>
        /// 门店代码
        /// </summary>
        public string? StoreCode { get; set; }
        /// <summary>
        /// 门店名称
        /// </summary>
        public string? StoreName { get; set; }
        /// <summary>
        /// 客户分组Id
        /// </summary>
        public long CustomerGroupId { get; set; }
        /// <summary>
        /// 客户分组代码
        /// </summary>
        public string? CustomerGroupCode { get; set; }
        /// <summary>
        /// 客户分组名称
        /// </summary>
        public string? CustomerGroupName { get; set; }
        /// <summary>
        /// 客户订单号
        /// </summary>
        public string CustomerOrderNumber { get; set; } = string.Empty;
        /// <summary>
        /// 客户PO号
        /// </summary>
        public string? CustomerPONumber { get; set; }
        /// <summary>
        /// 销售产品Id
        /// </summary>
        public long SalesSpuId { get; set; }
        /// <summary>
        /// 销售产品代码
        /// </summary>
        public string? SalesSpuCode { get; set; }
        /// <summary>
        /// 销售产品名称
        /// </summary>
        public string? SalesSpuName { get; set; }
        /// <summary>
        /// 销售产品描述
        /// </summary>
        public string? SalesSpuDescription { get; set; }
        /// <summary>
        /// 销售产品包装信息
        /// </summary>
        public string? SalesSpuPacketInfo { get; set; }
        /// <summary>
        /// 产品Id
        /// </summary>
        public long SpuId { get; set; }
        /// <summary>
        /// 产品代码
        /// </summary>
        public string? SpuCode { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string? SpuName { get; set; }
        /// <summary>
        /// 产品描述
        /// </summary>
        public string? SpuDescription { get; set; }
        /// <summary>
        /// 供应商Id
        /// </summary>
        public long? SupplierId { get; set; }
        /// <summary>
        /// 供应商代码
        /// </summary>
        public string? SupplierCode { get; set; }
        /// <summary>
        /// 供应商名称
        /// </summary>
        public string? SupplierName { get; set; }
        /// <summary>
        /// 供应商编号
        /// </summary>
        public string? SupplierNumber { get; set; }
        /// <summary>
        /// 订单时间
        /// </summary>
        public DateTime OrderOn { get; set; }
        /// <summary>
        /// 预计出货时间
        /// </summary>
        public DateTime? DeliveryOn { get; set; }
        /// <summary>
        /// 订单数量
        /// </summary>
        public int OrderQty { get; set; }
        /// <summary>
        /// 出库数量
        /// </summary>
        public int Qty { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string Status { get; set; } = string.Empty;
        /// <summary>
        /// 送仓库
        /// </summary>
        public bool SongCangKu { get; set; }
        /// <summary>
        /// 发料
        /// </summary>
        public bool FaLiao { get; set; }
        /// <summary>
        /// 扣账
        /// </summary>
        public bool KouZhang { get; set; }
        /// <summary>
        /// 送包装
        /// </summary>
        public bool SongBaoZhuang { get; set; }
        /// <summary>
        /// ETC
        /// </summary>
        public bool Etc { get; set; }
        /// <summary>
        /// 打唛
        /// </summary>
        public bool DaMai { get; set; }
        /// <summary>
        /// 黄油
        /// </summary>
        public bool HuangYou { get; set; }
        /// <summary>
        /// 打印条码
        /// </summary>
        public bool DaYinTiaoMa { get; set; }
        /// <summary>
        /// 换镜袋
        /// </summary>
        public bool HuanJingDai { get; set; }
        /// <summary>
        /// 贴背贴
        /// </summary>
        public bool TieBeiTie { get; set; }
        /// <summary>
        /// 打包
        /// </summary>
        public bool DaBao { get; set; }
        /// <summary>
        /// 装箱明细
        /// </summary>
        public bool ZhuangXiangMingXi { get; set; }
        /// <summary>
        /// 出货检查
        /// </summary>
        public bool ChuHuoJianCha { get; set; }
        /// <summary>
        /// 封箱
        /// </summary>
        public bool FengXiang { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string? Remark { get; set; }
        /// <summary>
        /// 是否打印
        /// </summary>
        public bool IsPrinted { get; set; }
        /// <summary>
        /// 打印人Id
        /// </summary>
        public long? PrinterId { get; set; }
        /// <summary>
        /// 打印人
        /// </summary>
        public string? Printer { get; set; }
        /// <summary>
        /// 打印时间
        /// </summary>
        public DateTime? PrintedTime { get; set; }
        /// <summary>
        /// 完成人Id
        /// </summary>
        public long? FinisherId { get; set; }
        /// <summary>
        /// 完成人
        /// </summary>
        public string? Finisher { get; set; }
        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime? FinishedTime { get; set; }
        /// <summary>
        /// 取消人Id
        /// </summary>
        public long? CancelerId { get; set; }
        /// <summary>
        /// 取消人
        /// </summary>
        public string? Canceler { get; set; }
        /// <summary>
        /// 取消时间
        /// </summary>
        public DateTime? CanceledTime { get; set; }
        /// <summary>
        /// 创建人Id
        /// </summary>
        public long? CreatorId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; } = string.Empty;
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreationTime { get; set; }
        /// <summary>
        /// 最后修改人Id
        /// </summary>
        public long? LastModifierId { get; set; }
        /// <summary>
        /// 最后修改人
        /// </summary>
        public string? LastModifier { get; set; }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime? LastModificationTime { get; set; }
    }
}
