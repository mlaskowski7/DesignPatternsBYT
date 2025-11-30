// In case you need some guidance: https://refactoring.guru/design-patterns/adapter
namespace DesignPattern.Adapter
{
    public class EmployeeAdapter : ITarget
    {
        private readonly BillingSystem thirdPartyBillingSystem = new();

        public void ProcessCompanySalary(string[,] employeesArray)
        {
           var employeeList = GetMatrixRows(employeesArray)
                .Where(e => e.Length >= 4)
                .Select(e => new Employee(int.Parse(e[0]), e[1], e[2], decimal.Parse(e[3])))
                .ToList();

            thirdPartyBillingSystem.ProcessSalary(employeeList);
        }

        private IEnumerable<string[]> GetMatrixRows(string[,] matrix)
        {
            var rows = matrix.GetLength(0);
            var cols = matrix.GetLength(1);
            for (var i = 0; i < rows; i++)
            {
                var row = new string[cols];
                for (var j = 0; j < cols; j++)
                {
                    row[j] = matrix[i, j];
                }

                yield return row;
            }
        }
    }
}
