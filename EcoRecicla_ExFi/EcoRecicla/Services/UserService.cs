using System;
using System.Data;
using System.Data.SqlClient;
using EcoRecicla.Data;
using EcoRecicla.Models;

namespace EcoRecicla.Services
{
    public class UserService
    {
        private readonly Database database = new Database();

        public DataTable GetAll()
        {
            return database.GetTable(@"
                SELECT U.IdUsuario, U.Nombre, U.Correo, U.Comunidad, U.Activo, U.FechaRegistro,
                       ISNULL((SELECT SUM(R.PuntosObtenidos) FROM RegistrosReciclaje R WHERE R.IdUsuario = U.IdUsuario), 0)
                       - ISNULL((SELECT SUM(C.PuntosUsados) FROM Canjes C WHERE C.IdUsuario = U.IdUsuario), 0) AS PuntosDisponibles
                FROM Usuarios U
                ORDER BY U.Nombre;");
        }

        public DataTable GetActive()
        {
            return database.GetTable("SELECT IdUsuario, Nombre FROM Usuarios WHERE Activo = 1 ORDER BY Nombre;");
        }

        public User GetById(int id)
        {
            DataTable table = database.GetTable(
                "SELECT IdUsuario, Nombre, Correo, Comunidad, Activo, FechaRegistro FROM Usuarios WHERE IdUsuario = @Id;",
                new SqlParameter("@Id", id));

            if (table.Rows.Count == 0)
                return null;

            DataRow row = table.Rows[0];
            return new User
            {
                Id = Convert.ToInt32(row["IdUsuario"]),
                Name = row["Nombre"].ToString(),
                Email = row["Correo"].ToString(),
                Community = row["Comunidad"].ToString(),
                IsActive = Convert.ToBoolean(row["Activo"]),
                CreatedAt = Convert.ToDateTime(row["FechaRegistro"])
            };
        }

        public void Save(User user)
        {
            if (user.Id == 0)
            {
                database.Execute(@"
                    INSERT INTO Usuarios (Nombre, Correo, Comunidad, Activo)
                    VALUES (@Nombre, @Correo, @Comunidad, @Activo);",
                    new SqlParameter("@Nombre", user.Name),
                    new SqlParameter("@Correo", user.Email),
                    new SqlParameter("@Comunidad", user.Community ?? string.Empty),
                    new SqlParameter("@Activo", user.IsActive));
            }
            else
            {
                database.Execute(@"
                    UPDATE Usuarios
                    SET Nombre = @Nombre, Correo = @Correo, Comunidad = @Comunidad, Activo = @Activo
                    WHERE IdUsuario = @Id;",
                    new SqlParameter("@Nombre", user.Name),
                    new SqlParameter("@Correo", user.Email),
                    new SqlParameter("@Comunidad", user.Community ?? string.Empty),
                    new SqlParameter("@Activo", user.IsActive),
                    new SqlParameter("@Id", user.Id));
            }
        }

        public bool Delete(int id)
        {
            int related = Convert.ToInt32(database.Scalar(@"
                SELECT (SELECT COUNT(*) FROM RegistrosReciclaje WHERE IdUsuario = @Id)
                     + (SELECT COUNT(*) FROM Canjes WHERE IdUsuario = @Id);",
                new SqlParameter("@Id", id)));

            if (related > 0)
            {
                database.Execute("UPDATE Usuarios SET Activo = 0 WHERE IdUsuario = @Id;", new SqlParameter("@Id", id));
                return false;
            }

            database.Execute("DELETE FROM Usuarios WHERE IdUsuario = @Id;", new SqlParameter("@Id", id));
            return true;
        }

        public int GetAvailablePoints(int userId)
        {
            object value = database.Scalar(@"
                SELECT ISNULL((SELECT SUM(PuntosObtenidos) FROM RegistrosReciclaje WHERE IdUsuario = @Id), 0)
                     - ISNULL((SELECT SUM(PuntosUsados) FROM Canjes WHERE IdUsuario = @Id), 0);",
                new SqlParameter("@Id", userId));
            return Convert.ToInt32(value);
        }
    }
}
