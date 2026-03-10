using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcCorePaginacionRegistros.Data;
using System.Data;
using ZapatillasPractica.Models;

#region Procedure
//create procedure SP_IMAGENES_ZAPATILLAS
//(@posicion int, @zapatilla int, @registros int OUT)
//as
//	select @registros = count(*) from IMAGENESZAPASPRACTICA
//	where IDPRODUCTO = @zapatilla
//	select IDIMAGEN, IDPRODUCTO, IMAGEN from
//	(select cast(row_number() over (order by IDIMAGEN) as int)
//	POSICION, IDIMAGEN, IDPRODUCTO, IMAGEN
//	from IMAGENESZAPASPRACTICA
//	where IDPRODUCTO = @zapatilla) QUERY
//	where (QUERY.POSICION >= @posicion and QUERY.POSICION < (@posicion + 1))
//go
#endregion

namespace ZapatillasPractica.Repositories
{
    public class RepositoryZapatillas
    {
        private ZapatillasContext context;

        public RepositoryZapatillas(ZapatillasContext context)
        {
            this.context = context;
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            return await this.context.Zapatillas.ToListAsync();
        }

        public async Task<Zapatilla> FindZapatilla(int id)
        {
            return await this.context.Zapatillas.FindAsync(id);        
        }

        public async Task<int> GetZapatillasCountAsync(int idzapa)
        {
            return await this.context.Imagenes.Where(z => z.IdProducto == idzapa).CountAsync();
        }

        public async Task<ImagenZapatilla> GetImagenesZapatillasOutAsync(int posicion, int idzapa)
        {
            string sql = "SP_IMAGENES_ZAPATILLAS @posicion, @zapatilla, @registros out";
            SqlParameter pamPosicion = new SqlParameter("@posicion", posicion);
            SqlParameter pamZapa = new SqlParameter("@zapatilla", idzapa);
            SqlParameter pamRegistros = new SqlParameter("@registros", 0);
            pamRegistros.Direction = ParameterDirection.Output;
            ImagenZapatilla zapatilla = await this.context.Imagenes.FromSqlRaw(sql, pamPosicion, pamZapa, pamRegistros).AsAsyncEnumerable().FirstOrDefaultAsync();
            //int registros = Convert.ToInt32(pamRegistros.Value);
            return zapatilla;
        }
    }
}
