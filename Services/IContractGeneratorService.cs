using CarMarketplace.Models;

namespace CarMarketplace.Services;

public interface IContractGeneratorService
{
    string GenerateContractText(Car car);
    string NumberToWords(int number);
}
