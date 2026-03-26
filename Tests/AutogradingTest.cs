namespace Tests;

using knightmoves;
using Xunit;

public class AutogradingTest
{
    [Fact]
    public void Should_Return_All_Tasks_When_The_FindAll_Method_Is_Called()
    {
        var repository = new TaskRepository();
        var tasks = repository.FindAll();
        Assert.Equal(8, tasks.Count());
    }

    [Fact]
    public void Should_Create_A_New_Task_With_The_Next_Id_When_Create_Is_Called()
    {
        var repository = new TaskRepository();
        var task = repository.Create(Status.ToDo, "test");
        Assert.Equal(8, task.Id);
        Assert.Equal(Status.ToDo, task.Status);
        Assert.Equal("test", task.Description);
    }

    [Fact]
    public void Should_Update_The_Task_That_Matches_The_Provided_Id_When_Update_Is_Called(){
        var repository = new TaskRepository();
        var task = repository.Update(0, Status.Doing, "test");
        Assert.Equal(0, task.Id);
        Assert.Equal(Status.Doing, task.Status);
        Assert.Equal("test", task.Description);
    }

    [Fact]
    public void Should_Do_Nothing_And_Return_Null_If_No_Match_Is_Found_For_The_Provided_Id_When_Update_Is_Called()
    {
        var repository = new TaskRepository();
        var task = repository.Update(100, Status.Doing, "test");
        Assert.Null(task);
    }

    [Fact]
    public void Should_Return_The_Task_That_Matches_The_Provided_Id_When_FindById_Is_Called()
    {
        var repository = new TaskRepository();
        var task = repository.FindById(0);
        Assert.Equal(0, task.Id);
    }

    [Fact]
    public void Should_Return_Null_If_No_Match_Is_Found_For_The_Provided_Id_When_FindById_Is_Called()
    {
        var repository = new TaskRepository();
        var task = repository.FindById(100);
        Assert.Null(task);
    }
}
