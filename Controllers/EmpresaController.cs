using Microsoft.EntityFrameworkCore;
using PesajeInteligente.Data;
using PesajeInteligente.Models;
namespace PesajeInteligente.Controllers
{
    public class EmpresaController
    {
        private readonly PesajeInteligenteContext _context;

        public EmpresaController()
        {
            _context = new PesajeInteligenteContext();
        }

        // Obtener todas las empresas
        public async Task<List<Empresa>> GetAllEmpresasAsync()
        {
            return await _context.Empresas.ToListAsync();
        }

        // Obtener empresas filtradas por nombre
        public async Task<List<Empresa>> GetEmpresasByNombreAsync(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return await GetAllEmpresasAsync();

            return await _context.Empresas
                .Where(e => e.Nombre.Contains(nombre))
                .ToListAsync();
        }

        // Obtener empresa por ID
        public async Task<Empresa> GetEmpresaByIdAsync(int id)
        {
            return await _context.Empresas.FindAsync(id);
        }

        // Crear nueva empresa
        public async Task<bool> CreateEmpresaAsync(Empresa empresa)
        {
            try
            {
                // Validar que el código no exista
                var existeCodigo = await _context.Empresas
                    .AnyAsync(e => e.Codigo == empresa.Codigo);

                if (existeCodigo)
                    throw new InvalidOperationException("Ya existe una empresa con ese código");

                _context.Empresas.Add(empresa);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Actualizar empresa
        public async Task<bool> UpdateEmpresaAsync(Empresa empresa)
        {
            try
            {
                // Validar que el código no exista en otra empresa
                var existeCodigo = await _context.Empresas
                    .AnyAsync(e => e.Codigo == empresa.Codigo && e.EmpresaID != empresa.EmpresaID);

                if (existeCodigo)
                    throw new InvalidOperationException("Ya existe otra empresa con ese código");

                _context.Empresas.Update(empresa);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Eliminar empresas
        public async Task<bool> DeleteEmpresasAsync(List<int> empresaIds)
        {
            try
            {
                var empresas = await _context.Empresas
                    .Where(e => empresaIds.Contains(e.EmpresaID))
                    .ToListAsync();

                _context.Empresas.RemoveRange(empresas);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Validar empresa
        public List<string> ValidateEmpresa(Empresa empresa)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(empresa.Nombre))
                errors.Add("El nombre es obligatorio");

            if (empresa.Codigo <= 0)
                errors.Add("El código debe ser mayor a 0");

            return errors;
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
