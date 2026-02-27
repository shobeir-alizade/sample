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
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using Devsharp.Core.Caching;
using Devsharp.Services.Catalog;
using Devsharp.Core.Tasks;
using Devsharp.Framework.Infrastructure.Filters;
using Microsoft.AspNetCore.Authorization;
using Devsharp.Framwork.Infrastructure.Filters;

namespace ShopWeb.Controllers
{

    [Authorize]
    public class CategoryController : DevsharpController
    {
       

        private readonly ICategoryService _categoryService = null;
        private readonly ILogger<CategoryController> _logger = null;
        private readonly ICacheManager _cacheManager = null;
      

        public CategoryController(StockQuantityTask stockQuantity, ICategoryService categoryService, ILogger<CategoryController> logger, ICacheManager cacheManager)
        {
            _categoryService = categoryService;
            _logger = logger;
            _cacheManager = cacheManager;
            
        }
        
        [HttpGet]
      
       [MyAutorize(Roles ="admin")]
        public async Task<IActionResult> GetAsync()
        {
           _ = User;

          
            return Ok(await _categoryService.SearchCategoriesAsync());
        }

        [HttpGet("find/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> Find(int id)
        {

            _logger.LogInformation(" ID Is {0} ",id);
            var categoryDTO =await _categoryService.SearchCategoryByIdAsync(id);
            if (categoryDTO == null)
            {
                _logger.LogWarning("Category by ID {0} Is NotFound ", id);
                return NotFound();
            }
            return Ok(categoryDTO);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> RegisterAsync([FromForm]CategoryDTO categoryDTO)
        {

            if (categoryDTO.ID != 0)
                return BadRequest();

            await _categoryService.RegisterCategoryAsync(categoryDTO);
            return CreatedAtAction("find", new { id = categoryDTO.ID }, categoryDTO);

        }


        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> UpdateAsync([FromForm]CategoryDTO categoryDTO)
        {
            if (!await _categoryService.IsExistsCategoryAsync(categoryDTO.ID))
            {
                return NotFound();
            }
            await _categoryService.UpdateCategoryAsync(categoryDTO);

            return NoContent();

        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> RemoveAsync(int id)
        {
          
            if (!await _categoryService.IsExistsCategoryAsync(id))
            {
                return NotFound();
            }

            await _categoryService.RemoveCategoryAsync(id);

            return Ok();
        }
    }
}