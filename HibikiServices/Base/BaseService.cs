using AutoMapper;
using FluentValidation;
using HibikiDomain.Base;
using HibikiRepository.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace HibikiServices.Base
{
    public class BaseService<TypeEntity> : IBaseService<TypeEntity> where TypeEntity : IBaseEntity
    {
        private readonly IBaseRepository<TypeEntity> _baseRepository;
        private readonly IMapper _mapper;
        public BaseService(IBaseRepository<TypeEntity> baseRepository, IMapper mapper)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
        }
        private void Validate(TypeEntity obj, AbstractValidator<TypeEntity> validator)
        {
            validator.ValidateAndThrow(obj);
        }
        public TypeOutputModel Create<TypeInputModel, TypeOutputModel, TypeValidator>(TypeInputModel inputModel)
            where TypeInputModel : class
            where TypeOutputModel : class
            where TypeValidator : AbstractValidator<TypeEntity>
        {
            var e = _mapper.Map<TypeEntity>(inputModel);
            Validate(e, Activator.CreateInstance<TypeValidator>());
            _baseRepository.Create(e);
            var outputModel = _mapper.Map<TypeOutputModel>(e);
            return outputModel;
        }

        public void Delete(int id)
        {
            _baseRepository.Delete(id);
        }

        public IEnumerable<TypeOutputModel> ReadAll<TypeOutputModel>() where TypeOutputModel : class
        {
            var entities = _baseRepository.ReadAll();
            return entities.Select(e => _mapper.Map<TypeOutputModel>(e));
        }

        public TypeOutputModel ReadById<TypeOutputModel>(int id) where TypeOutputModel : class
        {
            var entity = _baseRepository.ReadById(id);
            return _mapper.Map<TypeOutputModel>(entity);
        }

        public TypeOutputModel Update<TypeIntputModel, TypeOutputModel, TypeValidator>(TypeEntity entity)
            where TypeIntputModel : class
            where TypeOutputModel : class
            where TypeValidator : AbstractValidator<TypeEntity>
        {
            var e = _mapper.Map<TypeEntity>(entity);
            Validate(e, Activator.CreateInstance<TypeValidator>());
            _baseRepository.Update(e);
            return _mapper.Map<TypeOutputModel>(e);
        }
    }
}
