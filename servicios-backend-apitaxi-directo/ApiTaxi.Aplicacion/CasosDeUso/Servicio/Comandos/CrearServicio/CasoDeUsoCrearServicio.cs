using ApiTaxi.Aplicacion.CasosDeUso.Servicio.Dtos;
using ApiTaxi.Aplicacion.Contratos.Repositorios;
using ApiTaxi.Aplicacion.Execpciones;
using ApiTaxi.Aplicacion.Utilidades.Mediador;

namespace ApiTaxi.Aplicacion.CasosDeUso.Servicio.Comandos.CrearServicio
{
    public class CasoDeUsoCrearServicio : IRequestHandler<CmdCrearServicio, ServicioDto>
    {
        private readonly IRepositorioServicios _Repositorio;

        public CasoDeUsoCrearServicio(IRepositorioServicios repositorio)
        {
            _Repositorio = repositorio;
        }


        public async Task<ServicioDto> Handle(CmdCrearServicio request)
        {

            var servicio = await _Repositorio.RegistrarServicio(request);
            if (servicio is null)
            {
                throw new ExcepcionNoEncontrado();
            }

            return servicio;

        }


    }
}
