using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Todo.API.Data;
using Todo.API.Models;

namespace Todo.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private AppDbContext _context = new AppDbContext();

        [HttpGet]
        public List<TodoModel> GetTodos()
        {
            return _context.Todos.ToList();
        }

        [HttpPost]
        public ActionResult AddTodo([FromBody] TodoModel todo)
        {
            _context.Todos.Add(todo);
            _context.SaveChanges();
            return Created();
        }

        [HttpGet("{id}")]
        public TodoModel? GetTodoPeloID(Guid id)
        {
            return _context.Todos.Find(id);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteTodo(Guid id)
        {
            var todoEncontrado = _context.Todos.Find(id);

            if (todoEncontrado is null)
                return NotFound();

            _context.Todos.Remove(todoEncontrado);
            _context.SaveChanges();

            return NoContent();
        }

        [HttpPut("{id}")]
        public ActionResult UpdateTodo(Guid id)
        {
            var todoEncontrado = _context.Todos.Find(id);

            if (todoEncontrado is null)
                return NotFound();

            todoEncontrado.IsCompleted = !todoEncontrado.IsCompleted;

            _context.SaveChanges();

            return Ok(todoEncontrado);
        }
    }
}
