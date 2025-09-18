using System.ComponentModel.DataAnnotations;
namespace Demo.BusinessLogic.DataTrasferObjects.Department
{
    public class CreateDepartmentDto
    {
        public string Name { get; set; } = null!;
        [Range(10, int.MaxValue)]
        public string Code { get; set; } = null!;
        public string? Description { get; set; } = string.Empty;
        public DateOnly DateOfCreate { get; set; }
    }
}
