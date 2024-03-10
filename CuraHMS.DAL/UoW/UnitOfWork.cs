using CuraHMS.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.DAL.UoW
{
    public class UnitOfWork<T> : IDapperUnitOfWork<T> where T : class
    {
        private readonly IRepository<T> _repository;
        private readonly IComplexTypeRepository<T> _spRepository;

        public UnitOfWork(IRepository<T> repository, IComplexTypeRepository<T> spRepository)
        {
            _repository = repository;
            _spRepository = spRepository;
        }

        public IRepository<T> GetRepository()
        {
            return _repository;
        }

        public IComplexTypeRepository<T> GetSpRepository()
        {
            return _spRepository;
        }
    }
}
