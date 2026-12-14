using AutoMapper;
using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;

namespace DistribuidoraApi.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // ── Producto ──
            CreateMap<Producto, ProductoResponseDTO>()
                .ForMember(dest => dest.CodigoProducto, opt => opt.MapFrom(src => src.CodigoProducto));

            CreateMap<AddProductoRequestDTO, Producto>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.StockActual, opt => opt.Ignore())
                .ForMember(dest => dest.Activo, opt => opt.Ignore())
                .ForMember(dest => dest.Categoria, opt => opt.Ignore())
                .ForMember(dest => dest.UnidadMedida, opt => opt.Ignore());

            CreateMap<UpdateProductoRequest, Producto>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CodigoProducto, opt => opt.Ignore())   // el código no se cambia en el PUT
                .ForMember(dest => dest.StockActual, opt => opt.Ignore())
                .ForMember(dest => dest.Activo, opt => opt.Ignore())
                .ForMember(dest => dest.Categoria, opt => opt.Ignore())
                .ForMember(dest => dest.UnidadMedida, opt => opt.Ignore());

            // ── Categoría ──
            CreateMap<Categoria, CategoriaResponseDTO>();

            CreateMap<AddCategoriaRequestDTO, Categoria>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Productos, opt => opt.Ignore());

            // ── Unidad de medida ──
            CreateMap<UnidadMedida, UnidadMedidaResponseDTO>();

            CreateMap<AddUnidadMedidaRequestDTO, UnidadMedida>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<UpdateUnidadMedidaRequestDTO, UnidadMedida>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            // ── Cliente ──
            CreateMap<Cliente, ClienteResponseDTO>();
            CreateMap<AddClienteRequestDTO, Cliente>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<UpdateClienteRequestDTO, Cliente>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CodigoCliente, opt => opt.Ignore())
                .ForMember(dest => dest.NifCif, opt => opt.Ignore())
                .ForMember(dest => dest.Activo, opt => opt.Ignore());

            // ── Proveedor ──
            // ── Proveedor ──
            CreateMap<Proveedor, ProveedorResponseDTO>();

            CreateMap<AddProveedorRequestDTO, Proveedor>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Activo, opt => opt.Ignore());

            CreateMap<UpdateProveedorRequestDTO, Proveedor>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CodigoProveedor, opt => opt.Ignore())
                .ForMember(dest => dest.NifCif, opt => opt.Ignore())
                .ForMember(dest => dest.Activo, opt => opt.Ignore());

            // ── TipoIva ──
            CreateMap<TipoIva, TipoIvaResponseDTO>();
            CreateMap<AddTipoIvaRequestDTO, TipoIva>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<UpdateTipoIvaRequestDTO, TipoIva>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CodigoIva, opt => opt.Ignore());

            // ── Pedidos (solo respuestas) ──
            CreateMap<LineaPedidoVenta, LineaPedidoResponseDTO>()
                .ForMember(d => d.NombreProducto, o => o.MapFrom(s => s.Producto.Nombre));

            CreateMap<LineaPedidoCompra, LineaPedidoResponseDTO>()
                .ForMember(d => d.NombreProducto, o => o.MapFrom(s => s.Producto.Nombre));

            CreateMap<PedidoVentaImpuesto, PedidoImpuestoResponseDTO>();
            CreateMap<PedidoCompraImpuesto, PedidoImpuestoResponseDTO>();

            CreateMap<PedidoVenta, PedidoVentaResponseDTO>()
                .ForMember(d => d.RazonSocialCliente, o => o.MapFrom(s => s.Cliente.RazonSocial));

            CreateMap<PedidoCompra, PedidoCompraResponseDTO>()
                .ForMember(d => d.RazonSocialProveedor, o => o.MapFrom(s => s.Proveedor.RazonSocial));


        }
    }
}