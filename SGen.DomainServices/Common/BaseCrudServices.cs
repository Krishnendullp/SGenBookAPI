using LinqKit;
using Microsoft.EntityFrameworkCore;
using SGen.DataAccess.Helpers;
using SGen.DataAccess.Interfaces;
using SGen.Models.Common;
using SGen.Models.DTOs;
using System.Linq.Expressions;

namespace SGen.DomainServices.Common
{
    public class BaseCrudService<T> where T : class
    {
        public readonly IGenericRepository<T> _repository;
        public readonly IdentityModel _identity;
        public readonly IPrimaryKeyGenerator _key;


        public BaseCrudService(IGenericRepository<T> repository, IdentityServices identityService, IPrimaryKeyGenerator key)
        {
            _repository = repository;
            _identity = identityService.Identity;
            _key = key;
        }

        public async Task<T> CreateAsync(T entity)
        {
            SetProperty(entity, "TenantId", _identity.TenantId);
            SetProperty(entity, "CompanyId", _identity.CompanyId);
            SetProperty(entity, "CreatedDate", DateTime.UtcNow);
            SetProperty(entity, "CreatedBy", _identity.UserId);

            // Get PK property dynamically (যেটার উপর Key attribute আছে বা নাম Id দিয়ে শেষ)
            var pkProperty = typeof(T).GetProperties()
                                      .FirstOrDefault(p => Attribute.IsDefined(p, typeof(System.ComponentModel.DataAnnotations.KeyAttribute))
                                                        || p.Name.Equals("Id", StringComparison.OrdinalIgnoreCase)
                                                        || p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase));

            if (pkProperty == null)
                throw new InvalidOperationException($"No primary key property found for entity {typeof(T).Name}");

            // Generate PK dynamically
            var newPk = await _key.GenerateNextPk<T>(_identity.TenantId, _identity.CompanyId);

            // PK type-safe set
            pkProperty.SetValue(entity, Convert.ChangeType(newPk, pkProperty.PropertyType));


            await _repository.AddAsync(entity);
            return entity;
        }

        //public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate = null,
        //                                                                  Func<IQueryable<T>, IQueryable<T>> include = null)
        //{
        //    // Base tenant/company filter
        //    Expression<Func<T, bool>> tenantFilter = e =>
        //                        EF.Property<Guid>(e, "TenantId") == _identity.TenantId &&
        //                        EF.Property<Guid>(e, "CompanyId") == _identity.CompanyId;

        //    // Extra filter combine
        //    if (predicate != null)
        //        tenantFilter = tenantFilter.And(predicate); // LinqKit বা custom And extension লাগবে

        //    return await _repository.GetAllAsync(tenantFilter, include);
        //}

        //public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate = null,
        //                                                            Func<IQueryable<T>, IQueryable<T>> include = null)
        //{
        //    // Validate identity
        //    if (_identity == null || _identity.TenantId == Guid.Empty || _identity.CompanyId == Guid.Empty)
        //    {
        //        throw new ArgumentException("Invalid tenant or company identity.");
        //    }

        //    // Base tenant/company filter
        //    var tenantFilter = PredicateBuilder.New<T>(e =>
        //        EF.Property<Guid>(e, "TenantId") == _identity.TenantId &&
        //        EF.Property<Guid>(e, "CompanyId") == _identity.CompanyId);

        //    // Combine with additional predicate
        //    if (predicate != null)
        //    {
        //        tenantFilter = tenantFilter.And(predicate);
        //    }

        //    // Repository call without Compile()
        //    var data = await _repository.GetAllAsync(tenantFilter, include);
        //    return data;
        //}

        public async Task<SearchResponse<T>> GetAllAsync(SearchPayload payload)
        {
            // 1️⃣ Tenant/Company/IsActive base filter
            var predicate = PredicateBuilder.New<T>(e =>
                EF.Property<Guid>(e, "TenantId") == _identity.TenantId &&
                EF.Property<Guid>(e, "CompanyId") == _identity.CompanyId &&
                EF.Property<bool>(e, "IsActive") == true
            );

            // 2️⃣ Dynamic filters from payload.Filter
            if (payload.Filter != null && payload.Filter.Any())
            {
                foreach (var filter in payload.Filter)
                {
                    var parameter = Expression.Parameter(typeof(T), "e");

                    // EF.Property<TProperty>(e, fieldName)
                    var propertyAccess = Expression.Call(
                        typeof(EF),
                        nameof(EF.Property),
                        new[] { filter.Value.GetType() },
                        parameter,
                        Expression.Constant(filter.Field)
                    );

                    Expression condition;

                    if (filter.Value is string strVal)
                    {
                        // String হলে Contains ব্যবহার
                        condition = Expression.Call(
                            propertyAccess,
                            typeof(string).GetMethod("Contains", new[] { typeof(string) }),
                            Expression.Constant(strVal)
                        );
                    }
                    else
                    {
                        // Non-string হলে Equals ব্যবহার
                        condition = Expression.Equal(
                            propertyAccess,
                            Expression.Constant(filter.Value)
                        );
                    }

                    var lambda = Expression.Lambda<Func<T, bool>>(condition, parameter);
                    predicate = predicate.And(lambda);
                }
            }

            // 3️⃣ Sorting
            Func<IQueryable<T>, IQueryable<T>> sortFunc = query =>
            {
                if (payload.Sort != null && !string.IsNullOrEmpty(payload.Sort.Field))
                {
                    query = payload.Sort.Direction?.ToLower() == "desc"
                        ? query.OrderByDescending(e => EF.Property<object>(e, payload.Sort.Field))
                        : query.OrderBy(e => EF.Property<object>(e, payload.Sort.Field));
                }
                return query;
            };

            // 4️⃣ Query তৈরি (Filtering + Sorting)
            var queryable = _repository.SearchAllAsync()
                .Where(predicate);

            queryable = sortFunc(queryable);

            // 5️⃣ Pagination + Execute in DB
            var total = await queryable.CountAsync();
            var items = await queryable
                .Skip((payload.Page - 1) * payload.Size)
                .Take(payload.Size)
                .ToListAsync();

            // 6️⃣ Return response
            return new SearchResponse<T>
            {
                Items = items,
                Total = total
            };
        }


        public async Task<T?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(
                _identity.TenantId,
                _identity.CompanyId,
                id
            );

            if (entity == null)
                return null;

            // IsActive check
            if (!GetProperty<bool>(entity, "IsActive"))
                return null;

            return MatchesTenant(entity) ? entity : null;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            SetProperty(entity, "UpdatedDate", DateTime.UtcNow);
            SetProperty(entity, "UpdatedBy", _identity.UserId);

            _repository.Update(entity);
            return entity;
        }

        //public async Task DeleteAsync(int id)
        //{
        //    var entity = await _repository.GetByIdAsync(id);
        //    if (entity != null && MatchesTenant(entity))
        //    {
        //        _repository.Remove(entity);
        //    }
        //}

        private bool MatchesTenant(T entity)
        {
            return GetProperty<Guid>(entity, "TenantId") == _identity.TenantId &&
                   GetProperty<Guid>(entity, "CompanyId") == _identity.CompanyId;
        }

        private void SetProperty<TValue>(T entity, string propertyName, TValue value)
        {
            var prop = entity.GetType().GetProperty(propertyName);
            if (prop != null && prop.CanWrite)
            {
                prop.SetValue(entity, value);
            }
        }

        private TValue GetProperty<TValue>(T entity, string propertyName)
        {
            var prop = entity.GetType().GetProperty(propertyName);
            if (prop != null)
            {
                return (TValue)prop.GetValue(entity);
            }
            return default!;
        }
    }
}
