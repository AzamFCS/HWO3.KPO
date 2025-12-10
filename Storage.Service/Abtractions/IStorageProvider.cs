using Storage.Service.Domain;
namespace Storage.Service.Abtractions
{
    public interface IStorageProvider
    {
        Task<FileDescriptor> StoreAsync(
            byte[] data,
            string fileName,
            string contentType,
            CancellationToken ct);

        Task<(byte[] Data, FileDescriptor Meta)> GetAsync(
            string fileId,
            CancellationToken ct);

        Task<FileDescriptor> GetMetaAsync(
            string fileId,
            CancellationToken ct);

        Task<bool> DeleteAsync(
            string fileId,
            CancellationToken ct);
    }

}
