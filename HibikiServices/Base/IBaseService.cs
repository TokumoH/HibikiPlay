using FluentValidation;
using HibikiDomain.Base;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace HibikiServices.Base
{
    public interface IBaseService<TypeEntity> where TypeEntity : IBaseEntity
    {
        TypeOutputModel Create<TypeInputModel, TypeOutputModel, TypeValidator>(TypeInputModel inputModel) 
            where TypeInputModel : class 
            where TypeOutputModel : class
            where TypeValidator : AbstractValidator<TypeEntity>;

        TypeOutputModel ReadById<TypeOutputModel>(int id) 
            where TypeOutputModel : class;

        IEnumerable<TypeOutputModel> ReadAll<TypeOutputModel>() 
            where TypeOutputModel : class;

        TypeOutputModel Update<TypeIntputModel, TypeOutputModel, TypeValidator>(TypeEntity entity)
            where TypeIntputModel : class
            where TypeOutputModel : class
            where TypeValidator : AbstractValidator<TypeEntity>;

        void Delete(int id);
    }
}
