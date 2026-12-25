using Mapster;
using MXERP.Application.ExternalRetailOrderTrackings.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster
{
    public class ExternalRetailOrderTrackingRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config
                .ForType<ExternalRetailOrderTrackingSummary, ExternalRetailOrderTrackingDto>()
                .Map(dto => dto, domain => domain.ExternalRetailOrderTracking)
                .Map(dto => dto.OutDepartmentName, domain => domain.OutDepartment.Name)
                .Map(dto => dto.InDepartmentName, domain => domain.InDepartment.Name)
                .Map(dto => dto.WorkStepName, domain => domain.RetailOrderWorkStep.Name)
                .Map(dto => dto.EmployeeName, domain => domain.Employee.Name);
        }
    }
}
