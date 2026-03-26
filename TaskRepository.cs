using System.Collections.Generic;
using System.Linq;

namespace knightmoves;

public class TaskRepository
{
    private List<Task> tasks;
    private int counter;

    public TaskRepository()
    {
        tasks = new List<Task>();
        tasks.Add(new Task(counter++, Status.ToDo, "pack spikes for track meet"));
        tasks.Add(new Task(counter++, Status.ToDo, "make my bed"));
        tasks.Add(new Task(counter++, Status.ToDo, "walk the dog"));

        tasks.Add(new Task(counter++, Status.Doing, "write draft english paper"));
        tasks.Add(new Task(counter++, Status.Doing, "sanding art project"));

        tasks.Add(new Task(counter++, Status.Done, "wash the dishes"));
        tasks.Add(new Task(counter++, Status.Done, "finish math homework"));
        tasks.Add(new Task(counter++, Status.Done, "practice my trumpet"));
    }

    public IEnumerable<Task> FindAll()
    {
        return tasks;
    }

    public Task? FindById(int id)
    {
        return null;
    }

    public Task? Delete(int id)
    {
        return null;
    }

    public Task? Create(Status status, string description)
    {
        var task = new Task(counter++, status, description);
        tasks.Add(task);
        return task;
    }

    public Task? Update(int id, Status status, string description)
    {
        return null;
   }
}
