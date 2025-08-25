namespace Grpc.Client.Services
{
    public interface IGrpcService
    {
        string CallIntoGrpcService(string name);
    }
}