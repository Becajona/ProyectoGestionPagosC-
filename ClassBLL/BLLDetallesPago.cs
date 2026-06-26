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
    public class BLLDetallesPago
    {
        DALMySql obj1 = new DALMySql();

        public List<DetallesPago> MostrarDetalleTabla(ref string msj)
        {
            List<DetallesPago> listaDetalles = new List<DetallesPago>();
            string consulta = "select * from detallepago";
            MySqlConnection cna = obj1.conectarDB(ref msj);
            DataSet dsAtrapa = obj1.ConsultaDataSet(consulta, cna, ref msj);

            if (dsAtrapa != null && dsAtrapa.Tables.Count > 0)
            {
                foreach (DataRow row in dsAtrapa.Tables[0].Rows)
                {
                    DetallesPago detalles = new DetallesPago
                    {
                        IdDetallePago = Convert.ToInt32(row["idDetallepago"]),
                        Pago = Convert.ToInt32(row["pago"]),
                        NotaPaga = Convert.ToInt32(row["notapaga"]),
                        MontoNota = Convert.ToDouble(row["montonota"]),
                        Extra = Convert.ToString(row["extra"]),
                    };
                    listaDetalles.Add(detalles);
                }
            }

            return listaDetalles;
        }

        //NotaPaga
        public List<NotaCompra> MostrarNotaTabla(ref string msj)
        {
            List<NotaCompra> lista = new List<NotaCompra>();
            string consulta = "select * from notacompra";
            MySqlConnection cna = obj1.conectarDB(ref msj);
            DataSet dsAtrapa = obj1.ConsultaDataSet(consulta, cna, ref msj);

            if (dsAtrapa != null && dsAtrapa.Tables.Count > 0)
            {
                foreach (DataRow row in dsAtrapa.Tables[0].Rows)
                {
                    NotaCompra l = new NotaCompra
                    {
                        IdNotaCompra = Convert.ToInt32(row["idnotacompra"]),
                        NumeroNota = Convert.ToString(row["numeronota"]),
                        Fecha = Convert.ToDateTime(row["fecha"]),
                        Obra = Convert.ToInt32(row["Obra"]),
                        Proveedor = Convert.ToInt32(row["Proveedor"]),
                        Extra = Convert.ToString(row["extra"]),
                    };
                    lista.Add(l);
                }
            }
            return lista;
        }

        //DetalleContrarecibo
        public List<DetalleContrarecibo> MostrarDetalleContraTabla(ref string msj)
        {
            List<DetalleContrarecibo> lista = new List<DetalleContrarecibo>();
            string consulta = "select * from detallecontrarecibo";
            MySqlConnection cna = obj1.conectarDB(ref msj);
            DataSet dsAtrapa = obj1.ConsultaDataSet(consulta, cna, ref msj);

            if (dsAtrapa != null && dsAtrapa.Tables.Count > 0)
            {
                foreach (DataRow row in dsAtrapa.Tables[0].Rows)
                {
                    DetalleContrarecibo l = new DetalleContrarecibo
                    {
                        IdDetalleContrar = Convert.ToInt32(row["iddetallecontrar"]),
                        ContraRecibo = Convert.ToInt32(row["contrarecibo"]),
                        Nota = Convert.ToInt32(row["nota"]),
                        Total = Convert.ToDouble(row["total"]),
                        Pagada = Convert.ToSByte(row["pagada"]),
                        Extra = Convert.ToString(row["Extra"]),
                    };
                    lista.Add(l);
                }
            }
            return lista;
        }

        public bool CrearDetallePago(DetallesPago detallePago, ref string msj)
        {
            bool salida = false;
            string consulta = "INSERT INTO detallepago (pago, notapaga, montonota, extra) " +
                            "VALUES (@Pago, @NotaPaga, @MontoNota, @Extra)";
            List<MySqlParameter> parametros = new List<MySqlParameter>();

            parametros.Add(new MySqlParameter("@Pago", MySqlDbType.Int32));
            parametros.Add(new MySqlParameter("@NotaPaga", MySqlDbType.Int32));
            parametros.Add(new MySqlParameter("@MontoNota", MySqlDbType.Double));
            parametros.Add(new MySqlParameter("@Extra", MySqlDbType.VarChar, 150));

            parametros[0].Value = detallePago.Pago;
            parametros[1].Value = detallePago.NotaPaga;
            parametros[2].Value = detallePago.MontoNota;
            parametros[3].Value = detallePago.Extra;

            MySqlConnection conexion = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, conexion, ref msj, parametros);
            conexion.Close();

            return salida;
        }

        public bool ActualizarDetallePago(DetallesPago detallePago, ref string msj)
        {
            bool salida = false;

            string consulta = "UPDATE detallepago SET pago = @Pago, notapaga = @NotaPaga, montonota = @MontoNota, " +
                              "extra = @Extra WHERE idDetallepago = @IdDetallePago";
            List<MySqlParameter> parametros = new List<MySqlParameter>();

            parametros.Add(new MySqlParameter("@IdDetallePago", MySqlDbType.Int32));
            parametros.Add(new MySqlParameter("@Pago", MySqlDbType.Int32));
            parametros.Add(new MySqlParameter("@NotaPaga", MySqlDbType.Int32));
            parametros.Add(new MySqlParameter("@MontoNota", MySqlDbType.Double));
            parametros.Add(new MySqlParameter("@Extra", MySqlDbType.VarChar, 150));

            parametros[0].Value = detallePago.IdDetallePago;
            parametros[1].Value = detallePago.Pago;
            parametros[2].Value = detallePago.NotaPaga;
            parametros[3].Value = detallePago.MontoNota;
            parametros[4].Value = detallePago.Extra;

            MySqlConnection conexion = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, conexion, ref msj, parametros);
            conexion.Close();

            return salida;
        }

        public bool EliminarDetallePago(int idDetallePago, ref string msj)
        {
            bool salida = false;

            string consulta = "DELETE FROM detallepago WHERE idDetallepago = @IdDetallePago";

            List<MySqlParameter> parametros = new List<MySqlParameter>
            {
                new MySqlParameter("@IdDetallePago", idDetallePago)
            };

            MySqlConnection conexion = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, conexion, ref msj, parametros);
            conexion.Close();

            return salida;
        }
    }
}
