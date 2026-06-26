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
    public class BLLCategoriaMaterial
    {
        DALMySql obj1 = new DALMySql();

        public List<CategoriaMaterial> MostrarCategoriaTabla(ref string msj)
        {
            List<CategoriaMaterial> listaDetalles = new List<CategoriaMaterial>();
            string consulta = "select * from categoriamaterial";
            MySqlConnection cna = obj1.conectarDB(ref msj);
            DataSet dsAtrapa = obj1.ConsultaDataSet(consulta, cna, ref msj);

            if (dsAtrapa != null && dsAtrapa.Tables.Count > 0)
            {
                foreach (DataRow row in dsAtrapa.Tables[0].Rows)
                {
                    CategoriaMaterial detalles = new CategoriaMaterial
                    {
                        IdCategoria = Convert.ToInt32(row["idcategoria"]),
                        NombreCategoria = Convert.ToString(row["NomCategoria"]),
                        Extra = Convert.ToString(row["extra"]),
                    };
                    listaDetalles.Add(detalles);
                }
            }

            return listaDetalles;
        }
    }
}
