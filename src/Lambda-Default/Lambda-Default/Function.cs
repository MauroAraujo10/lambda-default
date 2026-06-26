using Amazon.Lambda.Core;

[assembly: LambdaSerializer(
    typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer)
)]
namespace Lambda_Default
{
    public class Function
    {
        public string Handler(string input, ILambdaContext? context)
        {
            return $"Lambda Funcionando - Input: {input}";
        }
    }
}
