using AutoMapper;
using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Mapper
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            // ============ Employee ============
            CreateMap<Employee, EmployeeDto>();

            CreateMap<CreateEmployeeRequest, Employee>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore());

            CreateMap<UpdateEmployeeRequest, Employee>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore());


            // ============ WeightBale ============
            CreateMap<WeightBaleHour, WeightBaleHourDto>();
            CreateMap<WeightBale, WeightBaleDto>();

            // ============ Operator ============
            CreateMap<Operator, OperatorDto>();

            CreateMap<CreateOperatorRequest, Operator>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())     // default true en la entidad
                .ForMember(d => d.CreatedAt, o => o.Ignore())    // lo pone la BD
                .ForMember(d => d.Productions, o => o.Ignore());

            CreateMap<UpdateOperatorRequest, Operator>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.Productions, o => o.Ignore());

            // ============ CuttingMachine ============
            CreateMap<CuttingMachine, CuttingMachineDto>();

            CreateMap<CreateCuttingMachineRequest, CuttingMachine>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.ProductStandards, o => o.Ignore())
                .ForMember(d => d.Productions, o => o.Ignore());

            CreateMap<UpdateCuttingMachineRequest, CuttingMachine>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.ProductStandards, o => o.Ignore())
                .ForMember(d => d.Productions, o => o.Ignore());

            // ============ Product ============
            CreateMap<Product, ProductDto>();

            CreateMap<CreateProductRequest, Product>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.MachineStandards, o => o.Ignore())
                .ForMember(d => d.Productions, o => o.Ignore());

            CreateMap<UpdateProductRequest, Product>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.MachineStandards, o => o.Ignore())
                .ForMember(d => d.Productions, o => o.Ignore());

            // ============ MachineProductStandard ============
            CreateMap<MachineProductStandard, MachineProductStandardDto>()
                .ForMember(d => d.MachineName, o => o.MapFrom(s => s.CuttingMachine != null ? s.CuttingMachine.MachineName : null))
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.ProductName : null));

            CreateMap<CreateMachineProductStandardRequest, MachineProductStandard>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.CuttingMachine, o => o.Ignore())
                .ForMember(d => d.Product, o => o.Ignore());

            CreateMap<UpdateMachineProductStandardRequest, MachineProductStandard>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CuttingMachineId, o => o.Ignore())
                .ForMember(d => d.ProductId, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.CuttingMachine, o => o.Ignore())
                .ForMember(d => d.Product, o => o.Ignore());

            // ============ Production ============
            CreateMap<Production, ProductionDto>();

            CreateMap<CreateProductionRequest, Production>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.Operator, o => o.Ignore())
                .ForMember(d => d.CuttingMachine, o => o.Ignore())
                .ForMember(d => d.Product, o => o.Ignore())
                .ForMember(d => d.Efficiency, o => o.Ignore());

            CreateMap<UpdateProductionRequest, Production>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.Operator, o => o.Ignore())
                .ForMember(d => d.CuttingMachine, o => o.Ignore())
                .ForMember(d => d.Product, o => o.Ignore())
                .ForMember(d => d.Efficiency, o => o.Ignore());

            // ============ Efficiency ============
            CreateMap<Efficiency, EfficiencyDto>();
        }
    }
}
