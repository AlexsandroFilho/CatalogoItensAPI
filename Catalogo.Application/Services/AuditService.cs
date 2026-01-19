using Catalogo.Application.Interfaces;
using Catalogo.Domain.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using MongoDB.Driver.Core.Configuration;
using System.Text.Json;


namespace Catalogo.Application.Services
{
    public class AuditService : IAuditService
    {
        private readonly string _connectionString;
        private readonly string _caminhoArquivo = "audit_logs.json";

        public AuditService(IConfiguration config)
        {
            // Apenas armazena a string, não tenta conectar no construtor
            _connectionString = config.GetConnectionString("MongoConnection");
        }

        public async Task RegistrarLog(string action, string userId, string payload)
        {
            Console.WriteLine($"[DEBUG] Iniciando log: {action}");
            var log = new AuditLog { Action = action, UserId = userId, Payload = payload };

            try
            {
                var client = new MongoClient(_connectionString);
                var database = client.GetDatabase("db_catalogo");
                var collection = database.GetCollection<AuditLog>("audit_logs");

                using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2)))
                {
                    await collection.InsertOneAsync(log, cancellationToken: cts.Token);
                    Console.WriteLine("[DEBUG] Sucesso no MongoDB");
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DEBUG] Mongo falhou ou deu timeout: {ex.Message}");
            }

            // Se chegou aqui, é porque o Mongo falhou. Vai para o arquivo JSON.
            try
            {
                var json = JsonSerializer.Serialize(log) + Environment.NewLine;
                await File.AppendAllTextAsync(_caminhoArquivo, json);
                Console.WriteLine("[DEBUG] Log salvo no arquivo JSON (Fallback)");
            }
            catch (Exception fileEx)
            {
                Console.WriteLine($"[DEBUG] Erro crítico até no arquivo: {fileEx.Message}");
            }
        }
    }
}
