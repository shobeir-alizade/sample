using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Devsharp.Data;
using Devsharp.Framework;
using Devsharp.Service.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mapster;
using Devsharp.Core.Extensions;
using Devsharp.Service.Extentions;
using Devsharp.Service.Catalog;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Devsharp.Service.Media;

namespace ShopWeb.Controllers
{

    public class ProductController : DevsharpController
    {


        private readonly IProductService _productService = null;
        private readonly ICategoryService _categoryService = null;
        private readonly IPictureService _pictureService = null;

        public ProductController(IProductService productService, ICategoryService categoryService, IPictureService pictureService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _pictureService = pictureService;
        }




        #region Products

        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
           

            return Ok(await _productService.SearchAllProductsAsync());
        }

        [HttpGet("find/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Find(int id)
        {
            var productDTO = await _productService.SearchPRoductByIdAsync(id);
            if (productDTO == null)
            {
                return NotFound();
            }
            return Ok(productDTO);
        }


        [HttpGet("Search")]
        public async Task<IActionResult> SearchProduct([FromQuery]ProductFilterDTO productFilterDTO)
        {

            return Ok(await _productService.SearchProductsAsync(productFilterDTO));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> RegisterAsync([FromForm]ProductDTO productDTO)
        {

            if (productDTO.ID != 0)
                return BadRequest();

            await _productService.RegisterProductAsync(productDTO);
            return CreatedAtAction("find", new { id = productDTO.ID }, productDTO);

        }


        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> UpdateAsync([FromForm]ProductDTO productDTO)
        {
            if (!await _productService.IsExistsProdcutAsync(productDTO.ID))
            {
                return NotFound();
            }
            await _productService.UpdateProductAsync(productDTO);

            return NoContent();

        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> RemoveAsync(int id)
        {

            if (!await _productService.IsExistsProdcutAsync(id))
            {
                return NotFound();
            }

            await _productService.RemoveProductAsync(id);

            return Ok();
        }

        #endregion

        #region ProductStockQuantity
        [HttpPut("UpdateProductStockQuantity")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> UpdateProductStockQuantityAsync([FromForm]ProductStockQuantityDTO productStockQuantityDTO)
        {

            if (!await _productService.IsExistsProdcutAsync(productStockQuantityDTO.ID))
            {
                return NotFound();
            }
            await _productService.UpdateProductStockQuantityAsync(productStockQuantityDTO);

            return NoContent();
        }

        #endregion

        #region ProductCategory
        [HttpPost("AddProductToCategory")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> AddProductToCategoryAsync([FromForm]ProductCategoryDTO productCategoryDTO)
        {
            if (!await _productService.IsExistsProdcutAsync(productCategoryDTO.ProductID))
            {
                return NotFound(" Product Not  Found By Id :" + productCategoryDTO.ProductID);
            }

            if (!await _categoryService.IsExistsCategoryAsync(productCategoryDTO.CategoryID))
            {
                return NotFound(" Category Not  Found By Id :" + productCategoryDTO.CategoryID);
            }

            await _productService.AddProductToCategory(productCategoryDTO);
            return Ok();

        }

        [HttpDelete("RemoveProductFromCategory")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> RemoveProductFromCategoryAsync([FromForm]ProductCategoryDTO productCategoryDTO)
        {
            if (!await _productService.IsExistsProdcutAsync(productCategoryDTO.ProductID))
            {
                return NotFound(" Product Not  Found By Id :" + productCategoryDTO.ProductID);
            }

            if (!await _categoryService.IsExistsCategoryAsync(productCategoryDTO.CategoryID))
            {
                return NotFound(" Category Not  Found By Id :" + productCategoryDTO.CategoryID);
            }

            await _productService.RemoveProductToCategory(productCategoryDTO);
            return Ok();

        }

        #endregion


        #region ProductPicture
        [HttpPost("AddProductToPicture")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> AddProductToPictureAsync([FromForm]ProductPictureDTO productPictureDTO)
        {
            if (!await _productService.IsExistsProdcutAsync(productPictureDTO.ProductID))
            {
                return NotFound(" Product Not  Found By Id :" + productPictureDTO.ProductID);
            }

            if (!await _pictureService.CheckExists(productPictureDTO.PictureID))
            {
                return NotFound(" Picture Not  Found By Id :" + productPictureDTO.PictureID);
            }

            await _productService.AddPictureForProduct(productPictureDTO);
            return Ok();

        }

        [HttpDelete("RemoveProductFromPicture")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> RemovePictureFromProductAsync([FromForm]ProductPictureDTO productPictureDTO)
        {
            if (!await _productService.IsExistsProdcutAsync(productPictureDTO.ProductID))
            {
                return NotFound(" Product Not  Found By Id :" + productPictureDTO.ProductID);
            }

            if (!await _pictureService.CheckExists(productPictureDTO.PictureID))
            {
                return NotFound(" Picture Not  Found By Id :" + productPictureDTO.PictureID);
            }

            await _productService.RemovePictureForProduct(productPictureDTO);
            // Remove Picture
            return Ok();

        }
        #endregion
    }
}