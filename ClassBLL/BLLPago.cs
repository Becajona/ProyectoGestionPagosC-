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
    public class BLLPago
    {
        DALMySql obj1 = new DALMySql();

        public List<Pago> MostrarPagoTabla(ref string msj)
        {
            List<Pago> ListaPagos = new List<Pago>();
            string consulta = "select * from pago";
            MySqlConnection cna = obj1.conectarDB(ref msj);
            DataSet dsAtrapa = obj1.ConsultaDataSet(consulta, cna, ref msj);

            if (dsAtrapa != null && dsAtrapa.Tables.Count > 0)
            {
                foreach (DataRow row in dsAtrapa.Tables[0].Rows)
                {
                    Pago pago = new Pago
                    {
                        IdPago = Convert.ToInt32(row["idpago"]),
                        Fecha = Convert.ToDateTime(row["fecha"]),
                        FormaPago = Convert.ToString(row["formapago"]),
                        MontoPago = Convert.ToDouble(row["montopago"]),
                        Extra = Convert.ToString(row["Extra"]),
                    };
                    ListaPagos.Add(pago);
                }
            }

            return ListaPagos;
        }

        public Boolean CrearPago(Pago pago, ref string msj)
        {
            Boolean salida = false;
            string consulta = "INSERT INTO pago (fecha, formapago, montopago, Extra) " +
                            "VALUES (@fecha, @formapago, @montopago, @Extra)";
            List<MySqlParameter> p = new List<MySqlParameter>();

            p.Add(new MySqlParameter("@fecha", MySqlDbType.Date, 150));
            p.Add(new MySqlParameter("@formapago", MySqlDbType.VarChar, 45));
            p.Add(new MySqlParameter("@montopago", MySqlDbType.Float));
            p.Add(new MySqlParameter("@Extra", MySqlDbType.VarChar, 145));

            p[0].Value = pago.Fecha;
            p[1].Value = pago.FormaPago;
            p[2].Value = pago.MontoPago;
            p[3].Value = pago.Extra;

            MySqlConnection cna = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, cna, ref msj, p);
            return salida;
        }

        public Boolean ActualizarPago(Pago pago, ref string msj)
        {
            Boolean salida = false;

            string consulta = "UPDATE pago SET fecha = @fecha, formapago = @formapago, montopago = @montopago, Extra = @Extra WHERE idpago = @idpago";
            List<MySqlParameter> o = new List<MySqlParameter>();

            o.Add(new MySqlParameter("@idpago", MySqlDbType.Int32));
            o.Add(new MySqlParameter("@fecha", MySqlDbType.Date, 150));
            o.Add(new MySqlParameter("@formapago", MySqlDbType.VarChar, 45));
            o.Add(new MySqlParameter("@montopago", MySqlDbType.Float));
            o.Add(new MySqlParameter("@Extra", MySqlDbType.VarChar, 145));

            o[0].Value = pago.IdPago;
            o[1].Value = pago.Fecha;
            o[2].Value = pago.FormaPago;
            o[3].Value = pago.MontoPago;
            o[4].Value = pago.Extra;

            MySqlConnection cna = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, cna, ref msj, o);
            return salida;
        }

        public bool EliminarPago(int idPago, ref string msj)
        {
            bool salida = false;

            string consulta = "DELETE FROM pago WHERE idpago = @IdPago";

            List<MySqlParameter> parametros = new List<MySqlParameter>
            {
                new MySqlParameter("@IdPago", idPago)
            };

            MySqlConnection conexion = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, conexion, ref msj, parametros);
            conexion.Close();

            return salida;
        }
    }
}
