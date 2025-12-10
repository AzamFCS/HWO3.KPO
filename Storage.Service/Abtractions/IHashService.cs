namespace Storage.Service.Abstractions;

public interface IHashService
{
    string ComputeSha256(byte[] data);
}
