using System;
using System.Data;
using System.Data.SqlClient;
using EcoRecicla.Data;
using EcoRecicla.Models;

namespace EcoRecicla.Services
{
    public class RewardService
    {
        private readonly Database database = new Database();

        public DataTable GetAll()
        {
            return database.GetTable(@"
                SELECT IdRecompensa, Nombre, Descripcion, PuntosRequeridos, Stock, Activa
                FROM Recompensas
                ORDER BY PuntosRequeridos, Nombre;");
        }

        public DataTable GetAvailable()
        {
            return database.GetTable(@"
                SELECT IdRecompensa, Nombre + ' · ' + CAST(PuntosRequeridos AS VARCHAR(12)) + ' pts' AS Descripcion
                FROM Recompensas
                WHERE Activa = 1 AND Stock > 0
                ORDER BY PuntosRequeridos, Nombre;");
        }

        public DataTable GetRedemptions()
        {
            return database.GetTable(@"
                SELECT TOP 12 C.IdCanje, U.Nombre AS Usuario, R.Nombre AS Recompensa,
                       C.PuntosUsados, C.FechaCanje
                FROM Canjes C
                INNER JOIN Usuarios U ON U.IdUsuario = C.IdUsuario
                INNER JOIN Recompensas R ON R.IdRecompensa = C.IdRecompensa
                ORDER BY C.FechaCanje DESC, C.IdCanje DESC;");
        }

        public Reward GetById(int id)
        {
            DataTable table = database.GetTable(@"
                SELECT IdRecompensa, Nombre, Descripcion, PuntosRequeridos, Stock, Activa
                FROM Recompensas WHERE IdRecompensa = @Id;",
                new SqlParameter("@Id", id));

            if (table.Rows.Count == 0)
                return null;

            DataRow row = table.Rows[0];
            return new Reward
            {
                Id = Convert.ToInt32(row["IdRecompensa"]),
                Name = row["Nombre"].ToString(),
                Description = row["Descripcion"].ToString(),
                RequiredPoints = Convert.ToInt32(row["PuntosRequeridos"]),
                Stock = Convert.ToInt32(row["Stock"]),
                IsActive = Convert.ToBoolean(row["Activa"])
            };
        }

        public void Save(Reward reward)
        {
            if (reward.Id == 0)
            {
                database.Execute(@"
                    INSERT INTO Recompensas (Nombre, Descripcion, PuntosRequeridos, Stock, Activa)
                    VALUES (@Nombre, @Descripcion, @Puntos, @Stock, @Activa);",
                    new SqlParameter("@Nombre", reward.Name),
                    new SqlParameter("@Descripcion", reward.Description ?? string.Empty),
                    new SqlParameter("@Puntos", reward.RequiredPoints),
                    new SqlParameter("@Stock", reward.Stock),
                    new SqlParameter("@Activa", reward.IsActive));
            }
            else
            {
                database.Execute(@"
                    UPDATE Recompensas
                    SET Nombre = @Nombre, Descripcion = @Descripcion, PuntosRequeridos = @Puntos,
                        Stock = @Stock, Activa = @Activa
                    WHERE IdRecompensa = @Id;",
                    new SqlParameter("@Nombre", reward.Name),
                    new SqlParameter("@Descripcion", reward.Description ?? string.Empty),
                    new SqlParameter("@Puntos", reward.RequiredPoints),
                    new SqlParameter("@Stock", reward.Stock),
                    new SqlParameter("@Activa", reward.IsActive),
                    new SqlParameter("@Id", reward.Id));
            }
        }

        public bool Delete(int id)
        {
            int related = Convert.ToInt32(database.Scalar(
                "SELECT COUNT(*) FROM Canjes WHERE IdRecompensa = @Id;",
                new SqlParameter("@Id", id)));

            if (related > 0)
            {
                database.Execute("UPDATE Recompensas SET Activa = 0 WHERE IdRecompensa = @Id;", new SqlParameter("@Id", id));
                return false;
            }

            database.Execute("DELETE FROM Recompensas WHERE IdRecompensa = @Id;", new SqlParameter("@Id", id));
            return true;
        }

        public string Redeem(int userId, int rewardId)
        {
            try
            {
                using (SqlConnection connection = database.CreateConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            int earned;
                            int used;
                            int required;
                            int stock;

                            using (SqlCommand pointsCommand = new SqlCommand(@"
                                SELECT ISNULL((SELECT SUM(PuntosObtenidos) FROM RegistrosReciclaje WHERE IdUsuario = @Usuario), 0),
                                       ISNULL((SELECT SUM(PuntosUsados) FROM Canjes WHERE IdUsuario = @Usuario), 0);", connection, transaction))
                            {
                                pointsCommand.Parameters.AddWithValue("@Usuario", userId);
                                using (SqlDataReader reader = pointsCommand.ExecuteReader())
                                {
                                    reader.Read();
                                    earned = reader.GetInt32(0);
                                    used = reader.GetInt32(1);
                                }
                            }

                            using (SqlCommand rewardCommand = new SqlCommand(@"
                                SELECT PuntosRequeridos, Stock FROM Recompensas
                                WHERE IdRecompensa = @Recompensa AND Activa = 1;", connection, transaction))
                            {
                                rewardCommand.Parameters.AddWithValue("@Recompensa", rewardId);
                                using (SqlDataReader reader = rewardCommand.ExecuteReader())
                                {
                                    if (!reader.Read())
                                        throw new ApplicationException("La recompensa ya no esta disponible.");

                                    required = reader.GetInt32(0);
                                    stock = reader.GetInt32(1);
                                }
                            }

                            if (stock <= 0)
                                throw new ApplicationException("No hay unidades disponibles de esta recompensa.");

                            if ((earned - used) < required)
                                throw new ApplicationException("El usuario no tiene puntos suficientes para este canje.");

                            using (SqlCommand insertCommand = new SqlCommand(@"
                                INSERT INTO Canjes (IdUsuario, IdRecompensa, PuntosUsados)
                                VALUES (@Usuario, @Recompensa, @Puntos);", connection, transaction))
                            {
                                insertCommand.Parameters.AddWithValue("@Usuario", userId);
                                insertCommand.Parameters.AddWithValue("@Recompensa", rewardId);
                                insertCommand.Parameters.AddWithValue("@Puntos", required);
                                insertCommand.ExecuteNonQuery();
                            }

                            using (SqlCommand stockCommand = new SqlCommand(@"
                                UPDATE Recompensas SET Stock = Stock - 1
                                WHERE IdRecompensa = @Recompensa;", connection, transaction))
                            {
                                stockCommand.Parameters.AddWithValue("@Recompensa", rewardId);
                                stockCommand.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            return "Canje realizado correctamente. Se utilizaron " + required + " puntos.";
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("No se pudo completar el canje.", ex);
            }
        }
    }
}
