using AutoMapper;
using FluentValidation;
using Pay.Application.Contract;
using Pay.Application.DTOs;
using Pay.Application.Request;
using Pay.Domain.Contracts;
using Pay.Domain.Entities;
using Pay.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pay.Application.Serviceses
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ProductService(
            IUnitOfWork uow,
            IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<ProductDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._products.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Product), id);
            return _mapper.Map<ProductDto>(entity);
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync(bool onlyActive = false, CancellationToken ct = default)
        {
            var list = onlyActive
                ? await _uow._products.GetAllActiveAsync(ct)
                : await _uow._products.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ProductDto>>(list);
        }

        public async Task<IEnumerable<ProductDto>> SearchByNameAsync(string name, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequestException("El nombre a buscar es requerido.");

            var list = await _uow._products.GetByNameAsync(name.Trim(), ct);
            return _mapper.Map<IEnumerable<ProductDto>>(list);
        }

        public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
        {

            if (await _uow._products.GetByProductCodeAsync(request.ProductCode.Trim(), ct) is not null)
                throw new BussinessRuleException($"Ya existe un producto con el código '{request.ProductCode}'.");

            var entity = _mapper.Map<Product>(request);
            await _uow._products.AddAsync(entity, ct);
            await _uow.SaveChanges(ct);

            return _mapper.Map<ProductDto>(entity);
        }

        public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default)
        {

            var entity = await _uow._products.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Product), id);

            var duplicate = await _uow._products.GetByProductCodeAsync(request.ProductCode.Trim(), ct);
            if (duplicate is not null && duplicate.Id != id)
                throw new BussinessRuleException($"Ya existe un producto con el código '{request.ProductCode}'.");

            _mapper.Map(request, entity);
            _uow._products.Update(entity);
            await _uow.SaveChanges(ct);

            return _mapper.Map<ProductDto>(entity);
        }

        public async Task DeactivateAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow._products.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(Product), id);

            if (!entity.IsActive)
                throw new BussinessRuleException("El producto ya está inactivo.");

            entity.IsActive = false;
            _uow._products.Update(entity);
            await _uow.SaveChanges(ct);
        }
    }
}
