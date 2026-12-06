using Microsoft.EntityFrameworkCore;
using MXERP.Application.TripleInvoices.Queries;
using MXERP.Domain.Brands;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.TripleInvoices;
using MXERP.Domain.Warehouses;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.TripleInvoices;

/// <summary>
/// 三联发票查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 TripleInvoiceQueryServiceImpl + TripleInvoiceQueryMapper.getByRetailOrderId。
/// 主表 + 门店/公司 + 右眼 7 张维表 + 左眼 7 张维表, 全部 LEFT JOIN, 一次投影成 Dto。
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class TripleInvoiceQueryService : ITripleInvoiceQueryService
{
    private readonly IReadOnlyRepository<TripleInvoice> _tripleInvoiceRepository;
    private readonly IReadOnlyRepository<Store> _storeRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;
    private readonly IReadOnlyRepository<CustomerSpu> _customerSpuRepository;
    private readonly IReadOnlyRepository<Brand> _brandRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="tripleInvoiceRepository">三联发票仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="customerSpuRepository">客户产品仓储</param>
    /// <param name="brandRepository">品牌仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    public TripleInvoiceQueryService(
        IReadOnlyRepository<TripleInvoice> tripleInvoiceRepository,
        IReadOnlyRepository<Store> storeRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<SalesSpu> salesSpuRepository,
        IReadOnlyRepository<CustomerSpu> customerSpuRepository,
        IReadOnlyRepository<Brand> brandRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository)
    {
        _tripleInvoiceRepository = tripleInvoiceRepository;
        _storeRepository = storeRepository;
        _companyRepository = companyRepository;
        _salesSpuRepository = salesSpuRepository;
        _customerSpuRepository = customerSpuRepository;
        _brandRepository = brandRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
    }

    /// <inheritdoc />
    public async Task<TripleInvoiceDto?> GetByRetailOrderIdAsync(long retailOrderId, CancellationToken cancellationToken = default)
    {
        IQueryable<TripleInvoice> invoiceQueryable = await _tripleInvoiceRepository.GetQueryableAsync();
        IQueryable<Store> storeQueryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<CustomerSpu> customerSpuQueryable = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Brand> brandQueryable = await _brandRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();

        IQueryable<TripleInvoiceDto> projected =
            from invoice in invoiceQueryable.Where(x => x.RetailOrderId == retailOrderId)
            join store in storeQueryable on invoice.StoreId equals store.Id into storeJoin
            from store in storeJoin.DefaultIfEmpty()
            join company in companyQueryable on invoice.CompanyId equals company.Id into companyJoin
            from company in companyJoin.DefaultIfEmpty()

            join salesSpuR in salesSpuQueryable on invoice.SalesSpuIdR equals salesSpuR.Id into salesSpuRJoin
            from salesSpuR in salesSpuRJoin.DefaultIfEmpty()
            join customerSpuR in customerSpuQueryable on invoice.CustomerSpuIdR equals (long?)customerSpuR.Id into customerSpuRJoin
            from customerSpuR in customerSpuRJoin.DefaultIfEmpty()
            join brandR in brandQueryable on (customerSpuR == null ? 0L : customerSpuR.BrandId) equals brandR.Id into brandRJoin
            from brandR in brandRJoin.DefaultIfEmpty()
            join spuR in spuQueryable on invoice.SpuIdR equals spuR.Id into spuRJoin
            from spuR in spuRJoin.DefaultIfEmpty()
            join supplierR in supplierQueryable on (spuR == null ? 0L : spuR.SupplierId) equals supplierR.Id into supplierRJoin
            from supplierR in supplierRJoin.DefaultIfEmpty()
            join warehouseR in warehouseQueryable on invoice.WarehouseIdR equals warehouseR.Id into warehouseRJoin
            from warehouseR in warehouseRJoin.DefaultIfEmpty()

            join salesSpuL in salesSpuQueryable on invoice.SalesSpuIdL equals salesSpuL.Id into salesSpuLJoin
            from salesSpuL in salesSpuLJoin.DefaultIfEmpty()
            join customerSpuL in customerSpuQueryable on invoice.CustomerSpuIdL equals (long?)customerSpuL.Id into customerSpuLJoin
            from customerSpuL in customerSpuLJoin.DefaultIfEmpty()
            join brandL in brandQueryable on (customerSpuL == null ? 0L : customerSpuL.BrandId) equals brandL.Id into brandLJoin
            from brandL in brandLJoin.DefaultIfEmpty()
            join spuL in spuQueryable on invoice.SpuIdL equals spuL.Id into spuLJoin
            from spuL in spuLJoin.DefaultIfEmpty()
            join supplierL in supplierQueryable on (spuL == null ? 0L : spuL.SupplierId) equals supplierL.Id into supplierLJoin
            from supplierL in supplierLJoin.DefaultIfEmpty()
            join warehouseL in warehouseQueryable on invoice.WarehouseIdL equals warehouseL.Id into warehouseLJoin
            from warehouseL in warehouseLJoin.DefaultIfEmpty()

            select new TripleInvoiceDto
            {
                Id = invoice.Id,
                Number = invoice.Number,
                CustomerInvoiceTitleNumber = invoice.CustomerInvoiceTitleNumber,
                CreatedOn = invoice.CreationTime,
                RetailOrderId = invoice.RetailOrderId,
                RetailOrderNumber = invoice.RetailOrderNumber,
                RetailOrderCustomerOrderNumber = invoice.RetailOrderCustomerOrderNumber,
                RetailOrderCustomerPONumber = invoice.RetailOrderCustomerPONumber,
                StoreId = invoice.StoreId,
                StoreCode = invoice.StoreCode,
                StoreName = store == null ? string.Empty : store.Name,
                CompanyId = invoice.CompanyId,
                CompanyCode = company == null ? string.Empty : company.Code,
                CompanyName = company == null ? string.Empty : company.Name,
                StoreNumber = invoice.StoreNumber,
                StoreInvoiceTitle = invoice.StoreInvoiceTitle,
                StoreAddress = invoice.StoreAddress,
                StoreTelephone = invoice.StoreTelephone,

                SalesSpuIdR = invoice.SalesSpuIdR,
                SalesSpuCodeR = invoice.SalesSpuCodeR,
                SalesSpuNameR = salesSpuR == null ? string.Empty : salesSpuR.Name,
                SalesSpuDescriptionR = salesSpuR == null ? null : salesSpuR.Description,
                SalesSpuPacketInfoR = salesSpuR == null ? null : salesSpuR.RetailOrderPacketInfo,
                CustomerSpuIdR = invoice.CustomerSpuIdR,
                CustomerSpuCodeR = invoice.CustomerSpuCodeR,
                CustomerSpuBagNumberR = customerSpuR == null ? null : customerSpuR.BagNumber,
                BrandIdR = customerSpuR == null ? null : customerSpuR.BrandId,
                BrandCodeR = brandR == null ? null : brandR.Code,
                BrandNameR = brandR == null ? null : brandR.Name,
                SpuIdR = invoice.SpuIdR,
                SpuCodeR = spuR == null ? string.Empty : spuR.Code,
                SpuNameR = spuR == null ? string.Empty : spuR.Name,
                SupplierIdR = spuR == null ? null : spuR.SupplierId,
                SupplierCodeR = supplierR == null ? null : supplierR.Code,
                WarehouseIdR = invoice.WarehouseIdR,
                WarehouseCodeR = warehouseR == null ? string.Empty : warehouseR.Code,
                DegreesTypeR = invoice.DegreesTypeR,
                Sphr = invoice.Sphr,
                Cylr = invoice.Cylr,
                Addr = invoice.Addr,
                DiameterR = invoice.DiameterR,
                Axisr = invoice.Axisr,
                Pdr = invoice.Pdr,
                Phr = invoice.Phr,
                BaseR = invoice.BaseR,
                CenterThicknessR = invoice.CenterThicknessR,
                KnifeSideR = invoice.KnifeSideR,
                DecenterR = invoice.DecenterR,
                PrismR = invoice.PrismR,
                QtyR = invoice.QtyR,

                SalesSpuIdL = invoice.SalesSpuIdL,
                SalesSpuCodeL = invoice.SalesSpuCodeL,
                SalesSpuNameL = salesSpuL == null ? string.Empty : salesSpuL.Name,
                SalesSpuDescriptionL = salesSpuL == null ? null : salesSpuL.Description,
                SalesSpuPacketInfoL = salesSpuL == null ? null : salesSpuL.RetailOrderPacketInfo,
                CustomerSpuIdL = invoice.CustomerSpuIdL,
                CustomerSpuCodeL = invoice.CustomerSpuCodeL,
                CustomerSpuBagNumberL = customerSpuL == null ? null : customerSpuL.BagNumber,
                BrandIdL = customerSpuL == null ? null : customerSpuL.BrandId,
                BrandCodeL = brandL == null ? null : brandL.Code,
                BrandNameL = brandL == null ? null : brandL.Name,
                SpuIdL = invoice.SpuIdL,
                SpuCodeL = spuL == null ? string.Empty : spuL.Code,
                SpuNameL = spuL == null ? string.Empty : spuL.Name,
                SupplierIdL = spuL == null ? null : spuL.SupplierId,
                SupplierCodeL = supplierL == null ? null : supplierL.Code,
                WarehouseIdL = invoice.WarehouseIdL,
                WarehouseCodeL = warehouseL == null ? string.Empty : warehouseL.Code,
                DegreesTypeL = invoice.DegreesTypeL,
                Sphl = invoice.Sphl,
                Cyll = invoice.Cyll,
                Addl = invoice.Addl,
                DiameterL = invoice.DiameterL,
                Axisl = invoice.Axisl,
                Pdl = invoice.Pdl,
                Phl = invoice.Phl,
                BaseL = invoice.BaseL,
                CenterThicknessL = invoice.CenterThicknessL,
                KnifeSideL = invoice.KnifeSideL,
                DecenterL = invoice.DecenterL,
                PrismL = invoice.PrismL,
                QtyL = invoice.QtyL,

                Remark = invoice.Remark,
            };

        return await projected.FirstOrDefaultAsync(cancellationToken);
    }
}
