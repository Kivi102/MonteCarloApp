//using System;
//using System.Collections.Generic;
using System.Data.SqlClient;
//using System.Windows.Forms;

namespace MonteCarloApp
{
    public class DatabaseHelper
    {
        private string connString = "Server=.;Database=MonteCarloDB;Trusted_Connection=True;";

        public DatabaseHelper()
        {
            CreateDatabaseIfNotExists();
        }

        private void CreateDatabaseIfNotExists()
        {
            try
            {
                using (var conn = new SqlConnection("Server=.;Trusted_Connection=True;"))
                {
                    conn.Open();
                    string checkDb = "SELECT COUNT(*) FROM sys.databases WHERE name = 'MonteCarloDB'";
                    using (var cmd = new SqlCommand(checkDb, conn))
                    {
                        if ((int)cmd.ExecuteScalar() == 0)
                        {
                            using (var createCmd = new SqlCommand("CREATE DATABASE MonteCarloDB", conn))
                            {
                                createCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                using (var conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string createTable = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Points' AND xtype='U')
                        CREATE TABLE Points (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            X FLOAT NOT NULL,
                            Y FLOAT NOT NULL,
                            IsHit BIT NOT NULL,
                            CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                        )";
                    using (var cmd = new SqlCommand(createTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SavePoints(List<(double x, double y, bool isHit)> points)
        {
            if (points == null || points.Count == 0)
                return;

            using (var conn = new SqlConnection(connString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    string query = "INSERT INTO Points (X, Y, IsHit) VALUES (@X, @Y, @IsHit)";
                    using (var cmd = new SqlCommand(query, conn, tran))
                    {
                        cmd.Parameters.Add("@X", System.Data.SqlDbType.Float);
                        cmd.Parameters.Add("@Y", System.Data.SqlDbType.Float);
                        cmd.Parameters.Add("@IsHit", System.Data.SqlDbType.Bit);

                        foreach (var p in points)
                        {
                            cmd.Parameters["@X"].Value = p.x;
                            cmd.Parameters["@Y"].Value = p.y;
                            cmd.Parameters["@IsHit"].Value = p.isHit;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tran.Commit();
                }
            }
        }

        public List<(double x, double y, bool isHit)> GetAllPoints()
        {
            var result = new List<(double, double, bool)>();
            using (var conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT X, Y, IsHit FROM Points ORDER BY Id";
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add((
                            Convert.ToDouble(reader["X"]),
                            Convert.ToDouble(reader["Y"]),
                            Convert.ToBoolean(reader["IsHit"])
                        ));
                    }
                }
            }
            return result;
        }

        public (int total, int hits) GetStats()
        {
            using (var conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = @"
                    SELECT 
                        COUNT(*) AS Total,
                        SUM(CASE WHEN IsHit = 1 THEN 1 ELSE 0 END) AS Hits
                    FROM Points";
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int total = reader["Total"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Total"]);
                        int hits = reader["Hits"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Hits"]);
                        return (total, hits);
                    }
                }
            }
            return (0, 0);
        }
    }
}