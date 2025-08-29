using Microsoft.EntityFrameworkCore;
using OnlineShopping.Pedidos.Domain.Aggregates;
using OnlineShopping.Pedidos.Domain.Events;
using OnlineShopping.Pedidos.Domain.Repositories;
using System.Text.Json;

namespace OnlineShopping.Pedidos.Infrastructure.Repositories
{
    namespace OnlineShopping.Pedidos.Infrastructure.Repositories
    {
        public class PedidoRepository : IPedidoRepository
        {
            private readonly EventStoreDbContext _context;

            // Injetamos o DbContext do Event Store, que é a única dependência de infraestrutura.
            public PedidoRepository(EventStoreDbContext context)
            {
                _context = context ?? throw new ArgumentNullException(nameof(context));
            }

            /// <summary>
            /// Carrega um agregado Pedido a partir de sua sequência de eventos.
            /// </summary>
            public async Task<Pedido?> GetByIdAsync(Guid id)
            {
                // 1. Busca todos os eventos para o AggregateId especificado, em ordem cronológica.
                // A ordenação é CRÍTICA para reconstruir o estado corretamente.
                var storedEvents = await _context.StoredEvents
                    .Where(e => e.AggregateId == id)
                    .OrderBy(e => e.CreatedAt)
                    .ToListAsync();

                if (storedEvents.Count == 0)
                {
                    // Se não há eventos, o agregado não existe.
                    return null;
                }

                // 2. Desserializa cada StoredEvent de volta para seu tipo de evento de domínio concreto.
                var domainEvents = storedEvents
                    .Select(se => DeserializeEvent(se.EventType, se.Data))
                    .Where(e => e is not null)
                    .Cast<PedidoEvent>() // Garante que a coleção é do tipo correto
                    .ToList();

                // 3. Cria uma nova instância do agregado e aplica os eventos para reconstruir seu estado.
                var pedido = new Pedido(); // Usa o construtor vazio para reconstrução
                pedido.Reconstituir(domainEvents);

                return pedido;
            }

            /// <summary>
            /// Persiste os eventos não comitados de um agregado Pedido no Event Store.
            /// </summary>
            public async Task SaveAsync(Pedido pedido)
            {
                // 1. Obtém a lista de eventos que ocorreram mas ainda não foram salvos.
                var uncommittedEvents = pedido.GetUncommittedEvents();

                if (!uncommittedEvents.Any())
                {
                    // Se não há novos eventos, não há nada a fazer.
                    return;
                }

                // 2. Transforma cada evento de domínio em um StoredEvent para persistência.
                var storedEvents = uncommittedEvents.Select(domainEvent =>
                {
                    return new StoredEvent
                    {
                        Id = Guid.NewGuid(),
                        AggregateId = pedido.Id,
                        EventType = domainEvent.GetType().Name, // Ex: "PedidoCriadoEvent"
                                                                // Serializa o evento para JSON. É crucial usar o tipo real do evento.
                        Data = JsonSerializer.Serialize(domainEvent, domainEvent.GetType()),
                        CreatedAt = DateTime.UtcNow
                    };
                });

                // 3. Adiciona os novos eventos ao DbContext e salva as mudanças no banco.
                await _context.StoredEvents.AddRangeAsync(storedEvents);
                await _context.SaveChangesAsync();

                // 4. IMPORTANTE: Limpa a lista de eventos não comitados do agregado
                // para garantir que não sejam salvos novamente na próxima operação.
                pedido.ClearUncommittedEvents();
            }

            /// <summary>
            /// Método de utilidade/auditoria para buscar os eventos brutos de um agregado.
            /// </summary>
            public async Task<IEnumerable<StoredEvent>> GetEventsByAggregateIdAsync(Guid aggregateId)
            {
                return await _context.StoredEvents
                    .AsNoTracking()
                    .Where(e => e.AggregateId == aggregateId)
                    .OrderBy(e => e.CreatedAt)
                    .ToListAsync();
            }

            /// <summary>
            /// Helper para desserializar a string JSON de volta para o tipo de evento de domínio correto.
            /// </summary>
            private PedidoEvent? DeserializeEvent(string eventType, string jsonData)
            {
                // Este é um ponto crucial. O sistema precisa saber como mapear o nome do tipo (string)
                // de volta para a classe C# correspondente.
                // Para um número limitado de eventos, um switch é simples e eficaz.
                // Em sistemas mais complexos, isso pode ser substituído por reflexão ou um registro de tipos.
                JsonSerializerOptions options = new JsonSerializerOptions(); // Pode configurar opções se necessário

                return eventType switch
                {
                    nameof(PedidoCriadoEvent) => JsonSerializer.Deserialize<PedidoCriadoEvent>(jsonData, options),
                    nameof(PedidoPagoEvent) => JsonSerializer.Deserialize<PedidoPagoEvent>(jsonData, options),
                    nameof(PedidoCanceladoEvent) => JsonSerializer.Deserialize<PedidoCanceladoEvent>(jsonData, options),
                    _ => throw new NotSupportedException($"O tipo de evento '{eventType}' não é suportado.")
                };
            }
        }
    }
}
