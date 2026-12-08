using Microsoft.AspNetCore.Mvc;
using ToDoListModel.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ToDoApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ToDoController : ControllerBase
	{
		// GET: api/<ToDoController>
		[HttpGet]
		public IEnumerable<string> Get()
		{
			List<string> ret = new List<string>();
			foreach(ToDoTask task in ToDoTask.ReadAll())
			{
				ret.Add(task.ToString());
			}
			return ret;
		}

		// GET api/<ToDoController>/5
		[HttpGet("{id}")]
		public string Get(int id)
		{
			ToDoTask? task = ToDoTask.Read(id);
			if(task is not null)
			{
				return task.ToString();
			}
			else
			{
				return "Taak niet gevonden";
			}
		}

		// POST api/<ToDoController>
		[HttpPost]
		public void Post([FromBody] string description)
		{
			ToDoTask newTask = new ToDoTask(description);
			newTask.Create();
		}

		// PUT api/<ToDoController>/5
		[HttpPut("{id}")]
		public void Put(int id, [FromBody] string value)
		{
		}

		// DELETE api/<ToDoController>/5
		[HttpDelete("{id}")]
		public string Delete(int id)
		{
			ToDoTask? task = ToDoTask.Read(id);
			if(task is not null)
			{
				if(task.DateTimeFinished is not null)
				{
					task.Delete();
					return $"Gelukt! Task {id} is verwijdert.";
				}
				else
				{
					return "Alleen afgeronde taken mogen verwijderd worden!";
				}
			}
			else
			{
				return "Taak niet gevonden";
			}
		}
	}
}
