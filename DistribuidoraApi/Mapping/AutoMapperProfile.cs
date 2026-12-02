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
        }
    }
}