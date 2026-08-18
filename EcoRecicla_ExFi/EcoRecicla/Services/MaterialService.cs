using System;
using System.Data;
using System.Data.SqlClient;
using EcoRecicla.Data;
using EcoRecicla.Models;

namespace EcoRecicla.Services
{
    public class MaterialService
    {
        private readonly Database database = new Database();

        public DataTable GetAll()
        {
            return database.GetTable(@"
                SELECT IdMaterial, Nombre, Categoria, PuntosPorKg, Activo
                FROM MaterialesReciclables
                ORDER BY Categoria, Nombre;");
        }

        public DataTable GetActive()
        {
            return database.GetTable(@"
                SELECT IdMaterial, Nombre + ' · ' + Categoria AS Descripcion
                FROM MaterialesReciclables
                WHERE Activo = 1
                ORDER BY Categoria, Nombre;");
        }

        public RecyclableMaterial GetById(int id)
        {
            DataTable table = database.GetTable(
                "SELECT IdMaterial, Nombre, Categoria, PuntosPorKg, Activo FROM MaterialesReciclables WHERE IdMaterial = @Id;",
                new SqlParameter("@Id", id));

            if (table.Rows.Count == 0)
                return null;

            DataRow row = table.Rows[0];
            return new RecyclableMaterial
            {
                Id = Convert.ToInt32(row["IdMaterial"]),
                Name = row["Nombre"].ToString(),
                Category = row["Categoria"].ToString(),
                PointsPerKg = Convert.ToDecimal(row["PuntosPorKg"]),
                IsActive = Convert.ToBoolean(row["Activo"])
            };
        }

        public void Save(RecyclableMaterial material)
        {
            if (material.Id == 0)
            {
                database.Execute(@"
                    INSERT INTO MaterialesReciclables (Nombre, Categoria, PuntosPorKg, Activo)
                    VALUES (@Nombre, @Categoria, @Puntos, @Activo);",
                    new SqlParameter("@Nombre", material.Name),
                    new SqlParameter("@Categoria", material.Category),
                    new SqlParameter("@Puntos", material.PointsPerKg),
                    new SqlParameter("@Activo", material.IsActive));
            }
            else
            {
                database.Execute(@"
                    UPDATE MaterialesReciclables
                    SET Nombre = @Nombre, Categoria = @Categoria, PuntosPorKg = @Puntos, Activo = @Activo
                    WHERE IdMaterial = @Id;",
                    new SqlParameter("@Nombre", material.Name),
                    new SqlParameter("@Categoria", material.Category),
                    new SqlParameter("@Puntos", material.PointsPerKg),
                    new SqlParameter("@Activo", material.IsActive),
                    new SqlParameter("@Id", material.Id));
            }
        }

        public bool Delete(int id)
        {
            int related = Convert.ToInt32(database.Scalar(
                "SELECT COUNT(*) FROM RegistrosReciclaje WHERE IdMaterial = @Id;",
                new SqlParameter("@Id", id)));

            if (related > 0)
            {
                database.Execute("UPDATE MaterialesReciclables SET Activo = 0 WHERE IdMaterial = @Id;", new SqlParameter("@Id", id));
                return false;
            }

            database.Execute("DELETE FROM MaterialesReciclables WHERE IdMaterial = @Id;", new SqlParameter("@Id", id));
            return true;
        }
    }
}
