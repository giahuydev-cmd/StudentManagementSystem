using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using StudentManagementSystem.Database;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories
{
    /// <summary>
    /// Truy xuat du lieu bang Semester trong SQL Server.
    /// </summary>
    internal class SemesterRepository
    {
        public List<Semester> GetAll()
        {
            const string sql = @"SELECT semesterId, name, startDate, endDate,
                                         registrationOpenDate, registrationCloseDate
                                  FROM Semester
                                  ORDER BY startDate DESC";

            DataTable table = DatabaseHelper.ExecuteQuery(sql);
            List<Semester> result = new List<Semester>();
            foreach (DataRow row in table.Rows)
            {
                result.Add(MapRow(row));
            }
            return result;
        }

        public Semester GetById(string semesterId)
        {
            const string sql = @"SELECT semesterId, name, startDate, endDate,
                                         registrationOpenDate, registrationCloseDate
                                  FROM Semester
                                  WHERE semesterId = @SemesterId";

            DataTable table = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@SemesterId", semesterId));
            return table.Rows.Count > 0 ? MapRow(table.Rows[0]) : null;
        }

        /// <summary>
        /// Business Rule (UC-06): thoi gian dang ky cua 1 hoc ky khong duoc trung
        /// voi thoi gian dang ky cua bat ky hoc ky nao khac.
        /// excludeSemesterId = null khi dang tao moi; = ma hoc ky hien tai khi dang sua (bo qua chinh no).
        /// </summary>
        public bool ExistsOverlappingRegistration(string excludeSemesterId, DateTime regOpen, DateTime regClose)
        {
            const string sql = @"SELECT COUNT(1) FROM Semester
                                  WHERE (@ExcludeId IS NULL OR semesterId <> @ExcludeId)
                                    AND registrationOpenDate <= @RegClose
                                    AND registrationCloseDate >= @RegOpen";

            SqlParameter excludeParam = new SqlParameter("@ExcludeId",
                (object)excludeSemesterId ?? DBNull.Value);

            object result = DatabaseHelper.ExecuteScalar(sql,
                excludeParam,
                new SqlParameter("@RegOpen", regOpen),
                new SqlParameter("@RegClose", regClose));

            return Convert.ToInt32(result) > 0;
        }

        public int Insert(Semester semester)
        {
            const string sql = @"INSERT INTO Semester
                                  (semesterId, name, startDate, endDate, registrationOpenDate, registrationCloseDate)
                                  VALUES
                                  (@SemesterId, @Name, @StartDate, @EndDate, @RegOpen, @RegClose)";

            return DatabaseHelper.ExecuteNonQuery(sql, BuildParameters(semester));
        }

        public int Update(Semester semester)
        {
            const string sql = @"UPDATE Semester
                                  SET name = @Name,
                                      startDate = @StartDate,
                                      endDate = @EndDate,
                                      registrationOpenDate = @RegOpen,
                                      registrationCloseDate = @RegClose
                                  WHERE semesterId = @SemesterId";

            return DatabaseHelper.ExecuteNonQuery(sql, BuildParameters(semester));
        }

        public int Delete(string semesterId)
        {
            const string sql = "DELETE FROM Semester WHERE semesterId = @SemesterId";
            return DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@SemesterId", semesterId));
        }

        private static SqlParameter[] BuildParameters(Semester semester)
        {
            return new[]
            {
                new SqlParameter("@SemesterId", semester.SemesterId),
                new SqlParameter("@Name", semester.Name),
                new SqlParameter("@StartDate", semester.StartDate),
                new SqlParameter("@EndDate", semester.EndDate),
                new SqlParameter("@RegOpen", semester.RegistrationOpenDate),
                new SqlParameter("@RegClose", semester.RegistrationCloseDate),
            };
        }

        private static Semester MapRow(DataRow row)
        {
            return new Semester
            {
                SemesterId = row["semesterId"].ToString(),
                Name = row["name"].ToString(),
                StartDate = Convert.ToDateTime(row["startDate"]),
                EndDate = Convert.ToDateTime(row["endDate"]),
                RegistrationOpenDate = Convert.ToDateTime(row["registrationOpenDate"]),
                RegistrationCloseDate = Convert.ToDateTime(row["registrationCloseDate"]),
            };
        }
    }
}
