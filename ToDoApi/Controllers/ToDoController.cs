using Microsoft.AspNetCore.Mvc;
using ToDoListModel.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ToDoApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ToDoController : ControllerBase
	{
		string TaskNotFoundMessage = "Taak niet gevonden";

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
		[HttpPut("{id}/description")]
		public string PutDescription(int id, [FromBody] string description)
		{
			ToDoTask? taskToChange = ToDoTask.Read(id);
			if(taskToChange is not null)
			{
				taskToChange.ChangeDescription(description);
				return $"Gelukt! De nieuwe beschrijving is {taskToChange.Description}.";
			}
			else
			{
				return TaskNotFoundMessage;
			}
		}

		[HttpPut("{id}/name")]
		public string PutName(int id, [FromBody] string newPerson)
		{
			ToDoTask? taskToChange = ToDoTask.Read(id);
			if(taskToChange is not null)
			{
				taskToChange.AssignPerson(newPerson);
				return $"Gelukt! De taak is nu van {taskToChange.AssignedName}";
			}
			else
			{
				return TaskNotFoundMessage;
			}
		}

		[HttpPut("{id}/finished")]
		public string PutFinishTask(int id)
		{
			ToDoTask? taskToFinish = ToDoTask.Read(id);
			if (taskToFinish is not null)
			{
				taskToFinish.FinishTask();
				return $"Gelukt! Taak {id} is afgerond.";
			}
			else
			{
				return TaskNotFoundMessage;
			}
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
					return $"Gelukt! Taak {id} is verwijdert.";
				}
				else
				{
					return "Alleen afgeronde taken mogen verwijderd worden!";
				}
			}
			else
			{
				return TaskNotFoundMessage;
			}
		}
	}
}
