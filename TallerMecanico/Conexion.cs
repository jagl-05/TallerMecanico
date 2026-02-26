using MySql.Data.MySqlClient;

namespace TallerMecanico
{
    public class Conexion
    {
        private string cadena =
         "Server=52.159.89.1;Port=3306;Database=taller_mecanico;Uid=proyecto;Pwd=Temporal1.;SslMode=Required;";

        public MySqlConnection Abrir()
        {
            var cn = new MySqlConnection(cadena);
            cn.Open();
            return cn;
        }
    }
}
