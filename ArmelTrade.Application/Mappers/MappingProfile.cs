using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using ArmelTrade.Domain.Entities;
using ArmelTrade.Application.DTOs;

namespace ArmelTrade.Application.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Liste DTO'su
            CreateMap<Product, ProductListDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.PrimaryImagePath, 
                    opt => opt.MapFrom(src => src.Images.Any() ? src.Images.First().FilePath : null));

            // Ürün Oluşturma DTO'su
            CreateMap<ProductCreateDto, Product>()
                .ForMember(dest => dest.Images, opt => opt.Ignore());

            // Ürün Güncelleme DTO'su
            CreateMap<ProductUpdateDto, Product>()
                .ForMember(dest => dest.Images, opt => opt.Ignore());

            // Geriye Dönük Mapping
            CreateMap<Product, ProductUpdateDto>();

            // Category Mapping
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug))
                .ReverseMap();

            // SubCategory Mapping
            CreateMap<SubCategory, SubCategoryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug))
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
                .ReverseMap();

            // Product -> ProductDetailDto
            CreateMap<Product, ProductDetailDto>()
                .ForMember(dest => dest.SKU, opt => opt.MapFrom(src => src.ProductCode))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.SubCategory, opt => opt.MapFrom(src => src.SubCategory))
                .ForMember(dest => dest.MainImagePath, opt => opt.MapFrom(src => 
                    GetMainImagePath(src.Images)))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images));

            // ProductImage -> ProductImageInfo
            CreateMap<ProductImage, ProductImageInfo>()
                .ForMember(dest => dest.ImagePath, opt => opt.MapFrom(src => src.FilePath))
                .ForMember(dest => dest.IsMainImage, opt => opt.MapFrom(src => src.IsPrimary));
        }

        // Helper method - Expression tree'de kullanılamaz, direkt MapFrom'da kullanılır
        private string? GetMainImagePath(ICollection<ProductImage> images)
        {
            if (images == null || images.Count == 0)
                return null;
            
            var primary = images.FirstOrDefault(x => x.IsPrimary);
            return primary?.FilePath ?? images.First().FilePath;
        }
    }
}