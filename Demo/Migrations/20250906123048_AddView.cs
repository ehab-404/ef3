using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class AddView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create Or Alter view DepartmentWorkers
                                   as
                                        Select E.Id as EmpId, E.EmpName, D.Id as DeptId, D.DeptName
                                        From Employees E
                                        Join Departments D
                                        On E.DepartmentId = D.Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop view DepartmentWorkers");
        }
    }
}
