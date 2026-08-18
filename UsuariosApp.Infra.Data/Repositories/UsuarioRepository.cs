using System;
using System.Collections.Generic;
using System.Text;
using UsuariosApp.DOMAIN.Entities;
using UsuariosApp.DOMAIN.Interfaces.Repositories;
using UsuariosApp.Infra.Data.Contexts;

namespace UsuariosApp.Infra.Data.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly SqlContext _sqlContext;

        public UsuarioRepository(SqlContext sqlContext)
        {
            _sqlContext = sqlContext;
        }

        public void AdicionarUsuario(Usuario usuario)
        {
            _sqlContext.Add(usuario);
            _sqlContext.SaveChanges();
        }

        public List<Usuario> ListarUsuarios()
        {
            throw new NotImplementedException();
        }
    }
}

