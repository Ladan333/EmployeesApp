using EmployeesApp.Web.Models;
using EmployeesApp.Web.Services;
namespace MVCUnitTest;

public class EmployeeServicesTest
{
    [Fact]
    
    // Checks if the hard coded employee list is loaded with the correct number of employees
    public void GetAll_GetEmployeeCount_ShouldBeFive()
    {
        var service = new EmployeeService();

        var employees = service.GetAll();

        Assert.Equal(5, employees.Count());
    }

    [Fact]
    public void GetAll_AddEmployee_GetEmployeeCount_ShouldBeSix()
    {
        var service = new EmployeeService();

        Employee employee = new Employee()
        {
            Id = 999,
            Name = "Test",
            Email = "Test@Test"
        };

        service.Add(employee);

        var employees = service.GetAll();
        Assert.Equal(6, employees.Count());
    }

    [Fact]
    public void GetAll_AddEmployee_CheckIfEmployeeExists_NameTestShouldExist()
    {
        var service = new EmployeeService();

        Employee employee = new Employee()
        {
            Id = 999,
            Name = "Test",
            Email = "Test@Test"
        };

        service.Add(employee);

        var employees = service.GetAll();
        var e = employees.FirstOrDefault(e => e.Name == "Test");

        Assert.NotNull(e);
        Assert.Equal("Test", e.Name);
    }

    [Fact]
    public void GetAll_AddEmployee_ChangeClockedInStatus_ShouldBeAbleToClockInAndOut()
    {
        var service = new EmployeeService();

        Employee employee = new Employee()
        {
            Id = 999,
            Name = "Test",
            Email = "Test@Test"
        };

        service.Add(employee);

        var employees = service.GetAll();
        var e = employees.FirstOrDefault(e => e.Name == "Test");

        service.ChangeClockedInStatus(e.Id);
        Assert.True(e.ClockedIn);

        service.ChangeClockedInStatus(e.Id);
        Assert.False(e.ClockedIn);
    }
    [Fact]
    public void GetAll_AddEmployee_ChangeClockedInStatus_ClockedOutAndInTimeShouldNotBeNullAfterClockingInOrOut()
    {
        var service = new EmployeeService();

        Employee employee = new Employee()
        {
            Id = 999,
            Name = "Test",
            Email = "Test@Test"
        };

        service.Add(employee);

        var employees = service.GetAll();
        var e = employees.FirstOrDefault(e => e.Name == "Test");

        service.ChangeClockedInStatus(e.Id);
        Assert.NotNull(e.LastClockedIn);

        service.ChangeClockedInStatus(e.Id);
        Assert.NotNull(e.LastClockedOut);
    }
}