using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data.Interfaces;

/* Create an interface for ProductDataStore
 */
public interface IProductDataStore
{
    Product GetProduct(string productIdentifier);
}