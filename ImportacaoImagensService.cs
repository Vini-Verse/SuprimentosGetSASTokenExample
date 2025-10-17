using Azure.Storage.Blobs;
using Azure.Storage.Sas;

namespace Suprimentos
{
    public class ImportacaoImagensService
    {
        private readonly StorageAccountConnectionString _storageAccountConnectionString;
        public ImportacaoImagensService(StorageAccountConnectionString storageAccountConnectionString)
        {
            _storageAccountConnectionString = storageAccountConnectionString;
        }
        public string GetSASToken(GetSASTokenRequest request)
        {
            int idPortal, idEmpresa, idUsuario;
            idPortal = 1; //Pegar do contexto
            idEmpresa = 2;
            idUsuario = 3;
            string nomeArquivo = request.NomeArquivo + idPortal + idEmpresa + idUsuario + ".zip";
            string nomeContainer = ((ContainersEnum.ContainerType)request.NomeContainer).ToString();
            //deve haver validacao do enum
            var blobServiceClient = new BlobServiceClient("UseDevelopmentStorage=true");
            var blobClient = blobServiceClient
                .GetBlobContainerClient(nomeContainer)
                .GetBlobClient(nomeArquivo);

            var sasTokenBuilder = new BlobSasBuilder
            {
                BlobContainerName = nomeContainer,
                BlobName = nomeArquivo,
                Resource = "b",
                StartsOn = DateTimeOffset.UtcNow,
                ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
            };

            sasTokenBuilder.SetPermissions(BlobSasPermissions.Write);

            var sasToken = sasTokenBuilder.ToSasQueryParameters(
                new Azure.Storage.StorageSharedKeyCredential(
                    _storageAccountConnectionString.AccountName,
                    _storageAccountConnectionString.AccountKey)
            ).ToString();

            return $"{blobClient.Uri}?{sasToken}";
        }
    }
}
