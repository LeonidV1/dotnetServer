using Microsoft.AspNetCore.Mvc;
using MyExamApp.models;

namespace MyExamApp.controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private static List<Category> _categories = new()
    {
        new Category { Id = 1, Name = "Электроника", Description = "Гаджеты и устройства" },
        new Category { Id = 2, Name = "Компьютерные аксессуары", Description = "Мыши, клавиатуры и т.д." }
    };
    private static int _nextId = 3;

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_categories);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var category = _categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
            return NotFound();
        return Ok(category);
    }

    [HttpPost]
    public IActionResult Create(Category category)
    {
        category.Id = _nextId++;
        _categories.Add(category);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Category updatedCategory)
    {
        var category = _categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
            return NotFound();
        
        category.Name = updatedCategory.Name;
        category.Description = updatedCategory.Description;
        
        return Ok(category);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var category = _categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
            return NotFound();
        
        _categories.Remove(category);
        return NoContent();
    }
}