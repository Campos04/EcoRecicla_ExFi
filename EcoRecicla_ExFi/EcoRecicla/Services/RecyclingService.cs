using System;
using System.Data;
using System.Data.SqlClient;
using EcoRecicla.Data;
using EcoRecicla.Models;

namespace EcoRecicla.Services
{
    public class RecyclingService
    {
        private readonly Database database = new Database();
        private readonly IPointsCalculator pointsCalculator;

        public RecyclingService()
        {
            pointsCalculator = new StandardPointsCalculator();
        }

        // Se inyecta el calculador para mostrar polimorfismo sin complicar la pagina.
        public RecyclingService(IPointsCalculator calculator)
        {
            pointsCalculator = calculator;
        }

        public DataTable GetAll()
        {
            return database.GetTable(@"
                SELECT R.IdRegistro, U.Nombre AS Usuario, M.Nombre AS Material,
                       R.CantidadKg, R.PuntosObtenidos, R.FechaRegistro
                FROM RegistrosReciclaje R
                INNER JOIN Usuarios U ON U.IdUsuario = R.IdUsuario
                INNER JOIN MaterialesReciclables M ON M.IdMaterial = R.IdMaterial
                ORDER BY R.FechaRegistro DESC, R.IdRegistro DESC;");
        }

        public DataTable GetRecent(int amount)
        {
            return database.GetTable(@"
                SELECT TOP (@Cantidad) U.Nombre AS Usuario, M.Nombre AS Material,
                       R.CantidadKg, R.PuntosObtenidos, R.FechaRegistro
                FROM RegistrosReciclaje R
                INNER JOIN Usuarios U ON U.IdUsuario = R.IdUsuario
                INNER JOIN MaterialesReciclables M ON M.IdMaterial = R.IdMaterial
                ORDER BY R.FechaRegistro DESC, R.IdRegistro DESC;",
                new SqlParameter("@Cantidad", amount));
        }

        public RecyclingRecord GetById(int id)
        {
            DataTable table = database.GetTable(@"
                SELECT IdRegistro, IdUsuario, IdMaterial, CantidadKg, PuntosObtenidos, FechaRegistro
                FROM RegistrosReciclaje WHERE IdRegistro = @Id;",
                new SqlParameter("@Id", id));

            if (table.Rows.Count == 0)
                return null;

            DataRow row = table.Rows[0];
            return new RecyclingRecord
            {
                Id = Convert.ToInt32(row["IdRegistro"]),
                UserId = Convert.ToInt32(row["IdUsuario"]),
                MaterialId = Convert.ToInt32(row["IdMaterial"]),
                WeightKg = Convert.ToDecimal(row["CantidadKg"]),
                PointsEarned = Convert.ToInt32(row["PuntosObtenidos"]),
                RecordDate = Convert.ToDateTime(row["FechaRegistro"])
            };
        }

        public int CalculatePoints(int materialId, decimal weightKg)
        {
            object value = database.Scalar(
                "SELECT PuntosPorKg FROM MaterialesReciclables WHERE IdMaterial = @Id;",
                new SqlParameter("@Id", materialId));

            decimal pointsPerKg = Convert.ToDecimal(value);
            return pointsCalculator.Calculate(weightKg, pointsPerKg);
        }

        public int Save(RecyclingRecord record)
        {
            record.PointsEarned = CalculatePoints(record.MaterialId, record.WeightKg);

            if (record.Id == 0)
            {
                database.Execute(@"
                    INSERT INTO RegistrosReciclaje (IdUsuario, IdMaterial, CantidadKg, PuntosObtenidos, FechaRegistro)
                    VALUES (@Usuario, @Material, @Cantidad, @Puntos, @Fecha);",
                    new SqlParameter("@Usuario", record.UserId),
                    new SqlParameter("@Material", record.MaterialId),
                    new SqlParameter("@Cantidad", record.WeightKg),
                    new SqlParameter("@Puntos", record.PointsEarned),
                    new SqlParameter("@Fecha", record.RecordDate));
            }
            else
            {
                database.Execute(@"
                    UPDATE RegistrosReciclaje
                    SET IdUsuario = @Usuario, IdMaterial = @Material, CantidadKg = @Cantidad,
                        PuntosObtenidos = @Puntos, FechaRegistro = @Fecha
                    WHERE IdRegistro = @Id;",
                    new SqlParameter("@Usuario", record.UserId),
                    new SqlParameter("@Material", record.MaterialId),
                    new SqlParameter("@Cantidad", record.WeightKg),
                    new SqlParameter("@Puntos", record.PointsEarned),
                    new SqlParameter("@Fecha", record.RecordDate),
                    new SqlParameter("@Id", record.Id));
            }

            return record.PointsEarned;
        }

        public void Delete(int id)
        {
            database.Execute("DELETE FROM RegistrosReciclaje WHERE IdRegistro = @Id;", new SqlParameter("@Id", id));
        }

        public decimal GetTotalKg()
        {
            return Convert.ToDecimal(database.Scalar("SELECT ISNULL(SUM(CantidadKg), 0) FROM RegistrosReciclaje;"));
        }

        public int GetTotalRecords()
        {
            return Convert.ToInt32(database.Scalar("SELECT COUNT(*) FROM RegistrosReciclaje;"));
        }

        public int GetTotalPoints()
        {
            return Convert.ToInt32(database.Scalar("SELECT ISNULL(SUM(PuntosObtenidos), 0) FROM RegistrosReciclaje;"));
        }

        public DataTable GetMaterialStats()
        {
            DataTable table = database.GetTable(@"
                SELECT M.Nombre, M.Categoria, ISNULL(SUM(R.CantidadKg), 0) AS TotalKg,
                       ISNULL(SUM(R.PuntosObtenidos), 0) AS Puntos
                FROM MaterialesReciclables M
                LEFT JOIN RegistrosReciclaje R ON R.IdMaterial = M.IdMaterial
                GROUP BY M.IdMaterial, M.Nombre, M.Categoria
                ORDER BY TotalKg DESC, M.Nombre;");

            decimal grandTotal = 0;
            foreach (DataRow row in table.Rows)
                grandTotal += Convert.ToDecimal(row["TotalKg"]);

            table.Columns.Add("Porcentaje", typeof(decimal));
            table.Columns.Add("BarWidth", typeof(string));

            foreach (DataRow row in table.Rows)
            {
                decimal value = Convert.ToDecimal(row["TotalKg"]);
                decimal percent = grandTotal == 0 ? 0 : Math.Round((value / grandTotal) * 100, 1);
                row["Porcentaje"] = percent;
                row["BarWidth"] = percent.ToString(System.Globalization.CultureInfo.InvariantCulture) + "%";
            }

            return table;
        }

        public DataTable GetUserStats()
        {
            return database.GetTable(@"
                SELECT U.Nombre,
                       ISNULL(SUM(R.CantidadKg), 0) AS TotalKg,
                       ISNULL(SUM(R.PuntosObtenidos), 0) AS PuntosGanados,
                       ISNULL((SELECT SUM(C.PuntosUsados) FROM Canjes C WHERE C.IdUsuario = U.IdUsuario), 0) AS PuntosUsados,
                       ISNULL(SUM(R.PuntosObtenidos), 0)
                       - ISNULL((SELECT SUM(C.PuntosUsados) FROM Canjes C WHERE C.IdUsuario = U.IdUsuario), 0) AS Saldo
                FROM Usuarios U
                LEFT JOIN RegistrosReciclaje R ON R.IdUsuario = U.IdUsuario
                GROUP BY U.IdUsuario, U.Nombre
                ORDER BY Saldo DESC, U.Nombre;");
        }
    }
}
