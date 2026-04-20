using DM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace DataAccess
{
    public class Repository<T>(GTCDbContext db) : IRepository<T> where T : BaseDM
    {
        private readonly GTCDbContext _db = db;

        public T? Find(object id)
        {
            return _db.Set<T>().Find(id);
        }

        public T? First()
        {
            try
            {
                return _db.Set<T>().First();

            }
            catch { return null; }
        }


        /*public IEnumerable<T> Insert(IEnumerable<T> entities)
        {
            try
            {
                if (entities == null)
                    throw new ArgumentNullException("entities");
                foreach (var entity in entities)
                {
                    if (entity.GetType().GetProperty("ID")?.PropertyType.Name == "Guid")
                        entity.GetType().GetProperty("ID")?.SetValue(entity, Guid.NewGuid());
                    if (entity.GetType().GetProperty("CreateDate") != null)
                        entity.GetType().GetProperty("CreateDate")?.SetValue(entity, DateTime.Now);
                    if (entity.GetType().GetProperty("DateUpdate") != null)
                        entity.GetType().GetProperty("DateUpdate")?.SetValue(entity, DateTime.Now);
                    if (entity.GetType().GetProperty("UpdateDate") != null)
                        entity.GetType().GetProperty("UpdateDate")?.SetValue(entity, DateTime.Now);
                    entity.DateUpdate = DateTime.Now;
                    entity.IsVisible = true;
                }
                _db.Set<T>().AddRange(entities);

                _db.SaveChanges();
                return entities;
            }
            catch (DbEntityValidationException dbEx)
            {
                throw new Exception(dbEx.Message, dbEx);
            }
        }*/


        //public IEnumerable<T> All(Guid id, string IDName)
        //{
        //    return _db.Set<T>()
        //              .AsEnumerable() // Switch to in-memory evaluation
        //              .Where(entity =>
        //              {
        //                  var property = entity.GetType().GetProperty(IDName);
        //                  return property != null && property.GetValue(entity)?.Equals(id) == true;
        //              });
        //}

        public List<T> Where(Expression<Func<T, bool>> predicate)
        {
            return [.. _db.Set<T>().Where(predicate)];
        }

        public IQueryable<T> Query()
        {
            return _db.Set<T>();
        }


        /*public virtual IQueryable<T> Find(DateTime dateTime)
        {
            if (dateTime < new DateTime(2020, 01, 01))
            {
                return _db.Set<T>().Where(c => c.IsVisible && c.DateUpdate > dateTime);
            }
            else
            {
                return _db.Set<T>().Where(c => c.DateUpdate > dateTime);
            }
        }*/





        /*public virtual IQueryable<T> Find(string prop, object propValue)
        {
            try
            {
                //var result2 = _db.Set<T>().Where(c => c.GetType().GetProperty(prop).GetValue(c, null).ToString()== propValue);
                //return result2;
                //var pv = entity.GetType().GetProperty(prop)?.GetValue(entity).ToString();
                var enName = typeof(T).Name;
                if (enName.EndsWith("y"))
                {
                    enName = enName.Remove(enName.Length - 1);
                    enName += "ies";
                }
                else if (enName.EndsWith("s"))
                {
                    enName += "es";
                }
                else
                {
                    enName += "s";
                }
                var query = "SELECT * From " + enName + " where [" + prop + "] = @value";
                var queryResult = _db.Set<T>().SqlQuery(
                    query
                    , new SqlParameter("@value", propValue)
                );
                var result = queryResult.AsQueryable();
                return result;
            }
            catch (DbEntityValidationException dbEx)
            {
                throw new Exception(dbEx.Message, dbEx);
            }
        }*/

        public T? FirstOrDefault(Expression<Func<T, bool>> predicate)
        {
            return _db.Set<T>().FirstOrDefault(predicate);
        }

        public T Insert(T entity)
        {
            try
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity));

                entity.ID = new Guid();
                entity.IsVisible = true;
                entity.DateCreate = DateTime.Now;

                var entry = _db.Set<T>().Add(entity);
                _db.SaveChanges();

                return entry.Entity;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message, e);
            }
        }



        public T Update(T entity)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(entity);

                if (entity.GetType().GetProperty("DateUpdate") != null)
                {
                    entity.GetType().GetProperty("DateUpdate")?.SetValue(entity, DateTime.Now);
                }

                entity.DateUpdate = DateTime.Now;
                entity.IsVisible = true;

                var id = entity.GetType().GetProperty("ID");
                var dbEntity = _db.Set<T>().Find(id!.GetValue(entity, null));

                _db.Entry(dbEntity!).CurrentValues.SetValues(entity);

                _db.SaveChanges();

                return dbEntity!;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        /*public bool Update(IEnumerable<T> entities)
        {
            try
            {
                if (entities == null)
                    throw new ArgumentNullException("entities is Null?!");

                foreach (var entity in entities)
                {
                    if (entity.GetType().GetProperty("DateUpdate") != null)
                        entity.GetType().GetProperty("DateUpdate")?.SetValue(entity, DateTime.Now);
                    if (entity.GetType().GetProperty("UpdateDate") != null)
                        entity.GetType().GetProperty("UpdateDate")?.SetValue(entity, DateTime.Now);
                    entity.DateUpdate = DateTime.Now;
                    var id = entity.GetType().GetProperty("ID");
                    var entity2 = _db.Set<T>().Find(id.GetValue(entity, null));
                    _db.Entry(entity2).CurrentValues.SetValues(entity);
                }
                _db.SaveChanges();
                return true;
            }
            catch (DbEntityValidationException dbEx)
            {
                throw new Exception(dbEx.Message, dbEx);
            }
        }*/

        /*public void Delete(object id)
        {
            try
            {
                if (id == null)
                    throw new ArgumentNullException("ID");
                var entity = this.Find(id);
                Delete(entity);
                //try
                //{
                //    _db.Set<T>().Remove(entity);
                //    _db.SaveChanges();
                //}
                //catch (Exception ex)
                //{
                //    //throw new Exception (ex.Message);
                //}
            }
            catch (DbEntityValidationException dbEx)
            {
                throw new Exception(dbEx.Message, dbEx);
            }
        }*/

        public T Delete(T entity)
        {
            try
            {
                if (entity == null)
                    throw new ArgumentNullException("entity");
                if (entity.GetType().GetProperty("DateUpdate") != null)
                    entity.GetType().GetProperty("DateUpdate")?.SetValue(entity, DateTime.Now);
                entity.DateUpdate = DateTime.Now;
                entity.IsVisible = false;
                _db.SaveChanges();
                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /*public void Delete(IEnumerable<T> entities)
        {
            try
            {
                if (entities == null)
                    throw new ArgumentNullException("entities");

                foreach (var entity in entities)
                {
                    Delete(entity);
                }
                //_db.SaveChanges();
            }
            catch (DbEntityValidationException dbEx)
            {
                throw new Exception(dbEx.Message, dbEx);
            }
        }*/

        public virtual IQueryable<T> Table
        {
            get
            {
                return _db.Set<T>();
            }
        }

        /// <summary>
        /// Gets a table with "no tracking" enabled (EF feature) Use it only when you load record(s) only for read-only operations
        /// </summary>
        /*public virtual IQueryable<T> TableNoTracking
        {
            get
            {
                return _db.Set<T>().AsNoTracking();
            }
        }*/

        /*public DateTime GetDbTime()
        {
            var dateQuery = _db.Database.SqlQuery<DateTime>("SELECT getdate()");
            DateTime serverDate = dateQuery.AsEnumerable().First();
            return serverDate;
        }*/

        //public int SaveChanges()
        //{
        //    return _db.SaveChanges();
        //}

        public IQueryable<T> AsQueryable
        {
            get { return _db.Set<T>().AsQueryable(); }
        }

        public void DetectChanges()
        {
            _db.ChangeTracker.DetectChanges();
        }
    }
}
