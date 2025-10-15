using DependencyInjection.Models;

namespace DependencyInjection.Interfaces
{
    public interface ISalaryCalculator
    {
        bool Supports(Employee employee);
        double Calculate(SalaryDetails salary);
    }
}
