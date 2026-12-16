namespace MXERP.Application.Summarys
{
    /// <summary>
    /// 外部出库单视图(扁平只读模型): 主表字段全部摊平, 关联门店/公司/销售产品/产品/供应商只用标量列
    /// </summary>
    public class ExternalLeaveStockOrderSummary
    {
        public long Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string ProductType { get; set; } = string.Empty;
        public long StoreId { get; set; }
        public string? StoreCode { get; set; }
        public string? StoreName { get; set; }
        public long CompanyId { get; set; }
        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }
        public string CustomerOrderNumber { get; set; } = string.Empty;
        public string? CustomerPONumber { get; set; }
        public long SalesSpuId { get; set; }
        public string? SalesSpuCode { get; set; }
        public string? SalesSpuName { get; set; }
        public string? SalesSpuDescription { get; set; }
        public string? SalesSpuPacketInfo { get; set; }
        public long SpuId { get; set; }
        public string? SpuCode { get; set; }
        public string? SpuName { get; set; }
        public string? SpuDescription { get; set; }
        public long? SupplierId { get; set; }
        public string? SupplierCode { get; set; }
        public string? SupplierName { get; set; }
        public string? SupplierNumber { get; set; }
        public DateTime OrderOn { get; set; }
        public DateTime? DeliveryOn { get; set; }
        public int OrderQty { get; set; }
        public int Qty { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool SongCangKu { get; set; }
        public bool FaLiao { get; set; }
        public bool KouZhang { get; set; }
        public bool SongBaoZhuang { get; set; }
        public bool Etc { get; set; }
        public bool DaMai { get; set; }
        public bool HuangYou { get; set; }
        public bool DaYinTiaoMa { get; set; }
        public bool HuanJingDai { get; set; }
        public bool TieBeiTie { get; set; }
        public bool DaBao { get; set; }
        public bool ZhuangXiangMingXi { get; set; }
        public bool ChuHuoJianCha { get; set; }
        public bool FengXiang { get; set; }
        public string? Remark { get; set; }
        public bool IsPrinted { get; set; }
        public long? PrinterId { get; set; }
        public string? Printer { get; set; }
        public DateTime? PrintedTime { get; set; }
        public long? FinisherId { get; set; }
        public string? Finisher { get; set; }
        public DateTime? FinishedTime { get; set; }
        public long? CancelerId { get; set; }
        public string? Canceler { get; set; }
        public DateTime? CanceledTime { get; set; }
        public long? CreatorId { get; set; }
        public string Creator { get; set; } = string.Empty;
        public DateTime CreationTime { get; set; }
        public long? LastModifierId { get; set; }
        public string? LastModifier { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
