using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL
{
    internal class ADOFrameWork
    {
        private readonly string _connectionString;
        public ADOFrameWork(string connectionString) 
        {
            _connectionString = connectionString;
        }

        public void Show()
        {
            string sql = "SELECT * FROM Participants";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine(reader.GetString(1));
                    }
                }
            }
            sql = $"""
                SELECT Participants.FIO AS 'ФИО', max(Results.TotalPoints) AS 'Баллов'
                FROM Results
                JOIN Participants on Results.ParticipantID = Participants.ParticipantID
                WHERE Results.PrizePlace = @PrizePlace
                GROUP BY Participants.FIO
                ORDER BY max(Results.TotalPoints) DESC, Participants.FIO
                """;
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@PrizePlace", System.Data.SqlDbType.Bit).Value = true;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader.GetString(0)} : {reader.GetInt32(1)}");
                    }
                }
            }

            sql = """
                UPDATE Trails
                SET TrailDifficulty = 'желтый'
                WHERE TrailDistance BETWEEN 2 AND 2.5
                """;
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@PrizePlace", System.Data.SqlDbType.Bit).Value = true;
                connection.Open();
                int updated = command.ExecuteNonQuery();
                Console.WriteLine($"Затронуто строк: {updated}");
            }

            sql = """
                DELETE FROM Trails
                WHERE TrailID IN (SELECT Trails.TrailID
                FROM Trails
                LEFT JOIN Tracks ON Tracks.TrailID = Trails.TrailID
                WHERE Tracks.TrackID IS NULL)
                """;
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                int updated = command.ExecuteNonQuery();
                Console.WriteLine($"Удалено строк: {updated}");
            }
        }
    }
}
