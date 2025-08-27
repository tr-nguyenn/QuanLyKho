using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public abstract class BaseDAL<T>
    {
        protected abstract string GetAllStoredProcedure { get; }
        protected abstract string InsertStoredProcedure { get; }
        protected abstract string UpdateStoredProcedure { get; }
        protected abstract string DeleteStoredProcedure { get; }
        protected abstract string SearchStoredProcedure { get; }

        protected abstract List<SqlParameter> CreateInsertParameters(T obj);
        protected abstract List<SqlParameter> CreateUpdateParameters(T obj);
        protected abstract List<SqlParameter> CreateDeleteParameters(T obj);
        protected abstract List<SqlParameter> CreateSearchParameters(string keyword);

        public DataTable GetAll()
        {
            using (SqlConnection conn = SqlConnectionData.Connect())
            {
                SqlCommand cmd = new SqlCommand(GetAllStoredProcedure, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public bool Insert(T obj)
        {
            using (SqlConnection conn = SqlConnectionData.Connect())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(InsertStoredProcedure, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddRange(CreateInsertParameters(obj).ToArray());
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(T obj)
        {
            using (SqlConnection conn = SqlConnectionData.Connect())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(UpdateStoredProcedure, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddRange(CreateUpdateParameters(obj).ToArray());
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(T obj)
        {
            using (SqlConnection conn = SqlConnectionData.Connect())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(DeleteStoredProcedure, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddRange(CreateDeleteParameters(obj).ToArray());
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable Search(string keyword)
        {
            using (SqlConnection conn = SqlConnectionData.Connect())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(SearchStoredProcedure, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddRange(CreateSearchParameters(keyword).ToArray());
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}
