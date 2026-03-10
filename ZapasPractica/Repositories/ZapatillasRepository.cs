using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ZapasPractica.Data;
using ZapasPractica.Models;

#region PROCEDURES
/*
    CREATE PROCEDURE SP_IMAGENES_ZAPATILLAS (@IDPRODUCTO INT, @POSICION INT)
    AS
        SELECT IDIMAGEN, IDPRODUCTO, IMAGEN FROM
		    (SELECT CAST(ROW_NUMBER() OVER(ORDER BY IDIMAGEN) AS INT) AS POSICION, IDIMAGEN, IDPRODUCTO, IMAGEN
		    FROM IMAGENESZAPASPRACTICA
		    WHERE IDPRODUCTO = @IDPRODUCTO) AS QUERY
	    WHERE QUERY.POSICION = @POSICION 
    GO
*/
#endregion

namespace ZapasPractica.Repositories
{
    public class ZapatillasRepository
    {
        private ZapasContext context;

        public ZapatillasRepository(ZapasContext context)
        {
            this.context = context;
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            return await this.context.Zapatillas.ToListAsync();
        }

        public async Task<Zapatilla> GetZapatillaByIdAsync(int id)
        {
            return await this.context.Zapatillas.Where(z => z.IdProducto == id).FirstOrDefaultAsync();
        }

        public async Task<int> GetNumeroRegistroImagenesAsync(int id)
        {
            return await this.context.Imagenes.Where(i => i.IdProducto == id).CountAsync();
        }

        public async Task<ImagenZapatilla> GetImagenProcedureAsync(int id, int posicion)
        {
            string sql = "SP_IMAGENES_ZAPATILLAS @IDPRODUCTO, @POSICION";
            SqlParameter pamPosi = new SqlParameter("@POSICION", posicion);
            SqlParameter pamId = new SqlParameter("@IDPRODUCTO", id);
            var consulta = this.context.Imagenes.FromSqlRaw(sql, pamPosi, pamId).AsEnumerable();
            ImagenZapatilla imagen = consulta.FirstOrDefault();
            return imagen;
        }
    }
}
