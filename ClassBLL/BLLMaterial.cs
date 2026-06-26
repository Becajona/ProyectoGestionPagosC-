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
    public class BLLMaterial
    {
        DALMySql obj1 = new DALMySql();

        public List<Material> MostrarMaterialTabla(ref string msj)
        {
            List<Material> listaObras = new List<Material>();
            string consulta = "select * from material";
            MySqlConnection cna = obj1.conectarDB(ref msj);
            DataSet dsAtrapa = obj1.ConsultaDataSet(consulta, cna, ref msj);

            if (dsAtrapa != null && dsAtrapa.Tables.Count > 0)
            {
                foreach (DataRow row in dsAtrapa.Tables[0].Rows)
                {
                    Material obra = new Material
                    {
                        IdMaterial = Convert.ToInt32(row["idmaterial"]),
                        NombreMaterial = Convert.ToString(row["NombreMat"]),
                        Marca = Convert.ToString(row["Marca"]),
                        Categoria = Convert.ToInt16(row["Categoria"]),
                        UnidadMedida = Convert.ToString(row["UnidadMedida"]),
                    };
                    listaObras.Add(obra);
                }
            }

            return listaObras;
        }

        public bool CrearMaterial(Material material, ref string msj)
        {
            bool salida = false;
            string consulta = "INSERT INTO material (NombreMat, Marca, Categoria, UnidadMedida) " +
                            "VALUES (@NombreMat, @Marca, @Categoria, @UnidadMedida)";
            List<MySqlParameter> parametros = new List<MySqlParameter>
            {
                new MySqlParameter("@NombreMat", material.NombreMaterial),
                new MySqlParameter("@Marca", material.Marca),
                new MySqlParameter("@Categoria", material.Categoria),
                new MySqlParameter("@UnidadMedida", material.UnidadMedida)
            };

            MySqlConnection conexion = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, conexion, ref msj, parametros);
            conexion.Close();

            return salida;
        }

        public bool ActualizarMaterial(Material material, ref string msj)
        {
            bool salida = false;
            string consulta = "UPDATE material SET NombreMat = @NombreMat, Marca = @Marca, Categoria = @Categoria, " +
                              "UnidadMedida = @UnidadMedida WHERE idmaterial = @IdMaterial";
            List<MySqlParameter> parametros = new List<MySqlParameter>
            {
                new MySqlParameter("@NombreMat", material.NombreMaterial),
                new MySqlParameter("@Marca", material.Marca),
                new MySqlParameter("@Categoria", material.Categoria),
                new MySqlParameter("@UnidadMedida", material.UnidadMedida),
                new MySqlParameter("@IdMaterial", material.IdMaterial)
            };

            MySqlConnection conexion = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, conexion, ref msj, parametros);
            conexion.Close();

            return salida;
        }

        public bool EliminarMaterial(int idMaterial, ref string msj)
        {
            bool salida = false;
            string consulta = "DELETE FROM material WHERE idmaterial = @IdMaterial";

            List<MySqlParameter> parametros = new List<MySqlParameter>
            {
                new MySqlParameter("@IdMaterial", idMaterial)
            };

            MySqlConnection conexion = obj1.conectarDB(ref msj);
            salida = obj1.ModificarDBseguro(consulta, conexion, ref msj, parametros);
            conexion.Close();

            return salida;
        }
    }
}
