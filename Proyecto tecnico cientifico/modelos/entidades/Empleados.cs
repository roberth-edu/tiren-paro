using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace modelos.entidades
{
    public class Empleados
    {
        private string nombreEmpleado;
        private string rol;
        private int telefono;
        private string emailEmpleado;
        private string Contraseña;
        private DateTime inicio;
        private int idPersona;

        public string NombreEmpleado { get => nombreEmpleado; set => nombreEmpleado = value; }
        public int Telefono { get => telefono; set => telefono = value; }
        public string EmailEmpleado { get => emailEmpleado; set => emailEmpleado = value; }
        public string Contraseña1 { get => Contraseña; set => Contraseña = value; }
        public DateTime Inicio { get => inicio; set => inicio = value; }
        public int IdPersona { get => idPersona; set => idPersona = value; }
        public string Rol { get => rol; set => rol = value; }

        public static DataTable mostraEmpleado()
        {


            SqlConnection sqlConnection = conexion.conexion.conectaDatabase();
            string comando = @"select usuarios.idUsuario,nombreUsuario as nombre,nombreRol as rol, telefono, email, contraseña, fechaInicioContrato as contrato from usuarios
                             inner join 
                             roles on roles.idRol = usuarios.idRol";

            SqlDataAdapter adapter = new SqlDataAdapter(comando, sqlConnection);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public bool insertarEmpleado()
        {
            SqlConnection sqlConnection = conexion.conexion.conectaDatabase();
            string insertRol = @"insert into roles(nombreRol) 
                                output inserted.idRol
                                values (@nombreRol)";
            int idRol;
            SqlCommand sql = new SqlCommand(insertRol, sqlConnection);
            sql.Parameters.AddWithValue("@nombreRol", rol);
            idRol = (int)sql.ExecuteScalar();


            string insertPersona = @"insert into usuarios (nombreUsuario, telefono, email,contraseña,fechaInicioContrato, idRol) 
                                          output inserted.idUsuario 
                                          values (@nombre, @telefono, @email,@contra,@fecha, @idRol)";

            using (SqlCommand cmd = new SqlCommand(insertPersona, sqlConnection))
            {
                cmd.Parameters.AddWithValue("@nombre", NombreEmpleado);
                cmd.Parameters.AddWithValue("@telefono", Telefono);
                cmd.Parameters.AddWithValue("@email", EmailEmpleado);
                cmd.Parameters.AddWithValue("@contra", Contraseña);
                cmd.Parameters.AddWithValue("@fecha", inicio);
                cmd.Parameters.AddWithValue("@idRol", idRol);
                idPersona = (int)cmd.ExecuteScalar();

                return true;
            }
            
        }
        public bool eliminarEmpleado()
        {
            SqlConnection sqlConnection = conexion.conexion.conectaDatabase();
            string comando = @"delete from usuarios where idUsuario = @idUsuario;
                               delete from roles where idRol = @idUsuario;";

            SqlCommand sqlCommand = new SqlCommand(comando, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@idUsuario", idPersona);
            if (sqlCommand.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool inicioDeSesion()
        {
            SqlConnection sqlConnection = conexion.conexion.conectaDatabase();
            // Verificar si la contraseña y el idUsuario coinciden
            //count sirve para contar el número de filas que coinciden con la consulta
            
            string comando = @"select count(*) from usuarios
                        where contraseña = @contraseña 
                        and usuarios.email = @contra";
            SqlCommand sqlCommand = new SqlCommand(comando, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@contraseña", Contraseña1);
            sqlCommand.Parameters.AddWithValue("@contra", nombreEmpleado);
            int count = Convert.ToInt32(sqlCommand.ExecuteScalar());


            return count > 0;
        }

        public bool actualizarEmpleado()
        {
            SqlConnection sql = conexion.conexion.conectaDatabase();
            string comando = @"update usuarios set nombreUsuario = @nombre, telefono=@telefono, email = @email, contraseña = @contra, idRol = (SELECT idRol FROM roles WHERE nombreRol = @rol)
            where idUsuario = @id";

            SqlCommand sqlCommand = new SqlCommand(comando, sql);
            sqlCommand.Parameters.AddWithValue("@nombre", NombreEmpleado);
            sqlCommand.Parameters.AddWithValue("@telefono", Telefono);
            sqlCommand.Parameters.AddWithValue("@email", EmailEmpleado);
            sqlCommand.Parameters.AddWithValue("@contra", Contraseña1);
            sqlCommand.Parameters.AddWithValue("@rol", Rol);
            sqlCommand.Parameters.AddWithValue("@id", idPersona);
            if (sqlCommand.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }


        }

    }
}
