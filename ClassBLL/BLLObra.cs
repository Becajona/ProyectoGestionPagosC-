using ClassDAL;
using ClassModelo;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassBLL
{
    public class BLLObra
    {
        DALMySql obj1 = new DALMySql();

        public List<Obra> MostrarObraTabla(ref string msj)
        {
            List<Obra> listaObras = new List<Obra>();
            string consulta = "select * from obra";
            MySqlConnection cna = obj1.conectarDB(ref msj);
            DataSet dsAtrapa = obj1.ConsultaDataSet(consulta, cna, ref msj);

            if (dsAtrapa != null && dsAtrapa.Tables.Count > 0)
            {
                foreach (DataRow row in dsAtrapa.Tables[0].Rows)
                {
                    Obra obra = new Obra
                    {
                        IdObra = Convert.ToInt32(row["idObra"]),
                        NombreObra = Convert.ToString(row["NombreObra"]),
                        Direccion = Convert.ToString(row["Direccion"]),
                        FechaInicio = Convert.ToDateTime(row["FechaInicio"]),
                        FechaFinal = Convert.ToDateTime(row["FechaFinal"]),
                        Dueño = Convert.ToString(row["Dueño"]),
                        Responsable = Convert.ToString(row["Responsable"]),
                        TelefonoResp = Convert.ToString(row["Tel_Resp"]),
                        CorreoResp = Convert.ToString(row["Correo_Resp"]),
                    };
                    listaObras.Add(obra);
                }
            }

            return listaObras;
        }

        public Boolean CrearObra(Obra obra, ref string msj)
        {
            Boolean salida = false;
            string consulta = "INSERT INTO obra (NombreObra, Direccion, FechaInicio, FechaFinal, Dueño, Responsable, Tel_Resp, Correo_Resp) " +
                            "VALUES (@NombreObra, @Direccion, @FechaInicio, @FechaFinal, @Dueño, @Responsable, @Tel_Resp, @Correo_Resp)";
            List<MySqlParameter> p = new List<MySqlParameter>();

            p.Add(new MySqlParameter("@NombreObra", MySqlDbType.VarChar, 150));
            p.Add(new MySqlParameter("@Direccion", MySqlDbType.VarChar, 150));
            p.Add(new MySqlParameter("@FechaInicio", MySqlDbType.Date));
            p.Add(new MySqlParameter("@FechaFinal", MySqlDbType.Date));
            p.Add(new MySqlParameter("@Dueño", MySqlDbType.VarChar, 150));
            p.Add(new MySqlParameter("@Responsable", MySqlDbType.VarChar, 150));
            p.Add(new MySqlParameter("@Tel_Resp", MySqlDbType.VarChar, 50));
            p.Add(new MySqlParameter("@Correo_Resp", MySqlDbType.VarChar, 100));

            p[0].Value = obra.NombreObra;
            p[1].Value = obra.Direccion;
            p[2].Value = obra.FechaInicio;
            p[3].Value = obra.FechaFinal;
            p[4].Value = obra.Dueño;
            p[5].Value = obra.Responsable;
            p[6].Value = obra.TelefonoResp;
            p[7].Value = obra.CorreoResp;

            MySqlConnection cna = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, cna, ref msj, p);
            return salida;
        }


        public Boolean ActualizarObra(Obra obra, ref string msj)
        {
            Boolean salida = false;

            string consulta = "UPDATE obra SET NombreObra = @NombreObra, Direccion = @Direccion, FechaInicio = @FechaInicio, " +
                              "FechaFinal = @FechaFinal, Dueño = @Dueño, Responsable = @Responsable, Tel_Resp = @Tel_Resp, " +
                              "Correo_Resp = @Correo_Resp WHERE idObra = @IdObra";
            List<MySqlParameter> o = new List<MySqlParameter>();

            o.Add(new MySqlParameter("IdObra", MySqlDbType.Int32));
            o.Add(new MySqlParameter("NombreObra", MySqlDbType.VarChar, 150));
            o.Add(new MySqlParameter("Direccion", MySqlDbType.VarChar, 250));
            o.Add(new MySqlParameter("FechaInicio", MySqlDbType.DateTime));
            o.Add(new MySqlParameter("FechaFinal", MySqlDbType.DateTime));
            o.Add(new MySqlParameter("Dueño", MySqlDbType.VarChar, 200));
            o.Add(new MySqlParameter("Responsable", MySqlDbType.VarChar, 200));
            o.Add(new MySqlParameter("Tel_Resp", MySqlDbType.VarChar, 20));
            o.Add(new MySqlParameter("Correo_Resp", MySqlDbType.VarChar, 250));


            o[0].Value = obra.IdObra;
            o[1].Value = obra.NombreObra;
            o[2].Value = obra.Direccion;
            o[3].Value = obra.FechaInicio;
            o[4].Value = obra.FechaFinal;
            o[5].Value = obra.Dueño;
            o[6].Value = obra.Responsable;
            o[7].Value = obra.TelefonoResp;
            o[8].Value = obra.CorreoResp;

            MySqlConnection cna = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, cna, ref msj, o);
            return salida;

        }

        public bool EliminarObra(int idObra, ref string msj)
        {
            bool salida = false;

            string consulta = "DELETE FROM obra WHERE idObra = @IdObra";

            List<MySqlParameter> parametros = new List<MySqlParameter>
            {
                new MySqlParameter("@IdObra", idObra)
            };

            MySqlConnection conexion = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, conexion, ref msj, parametros);
            conexion.Close();

            return salida;
        }
    }
}
