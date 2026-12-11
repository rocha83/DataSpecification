using System;

namespace Rochas.Data.Specification.Interfaces
{
    /// <summary>
    /// Contrato opt-in de cache com semântica atômica e TTL.
    ///
    /// Derivado de <see cref="ICacheProvider"/> (que permanece intacto) para não
    /// quebrar implementadores existentes. Serve para idempotência/dedupe:
    /// <see cref="TryAdd(object, object, TimeSpan)"/> é a primitiva de "claim"
    /// (ganha a corrida quem insere primeiro) e <see cref="TryExpire(object, TimeSpan)"/>
    /// controla a janela de vida da chave.
    ///
    /// Implementações vivem na lib Rochas.CacheIndexer. Consumidores devem detectar
    /// por pattern (`provider is IAtomicCacheProvider`) e nunca assumir atomicidade
    /// em quem só implementa <see cref="ICacheProvider"/>.
    /// </summary>
    public interface IAtomicCacheProvider : ICacheProvider
    {
        /// <summary>
        /// Insere o item apenas se a chave estiver ausente (ou expirada).
        /// Retorna <c>true</c> somente para o vencedor da corrida.
        /// </summary>
        /// <param name="cacheKey">Chave de negócio (serializada como em <see cref="ICacheProvider"/>).</param>
        /// <param name="cacheItem">Item a armazenar.</param>
        /// <param name="ttl">Janela de vida da chave; deve ser positiva.</param>
        bool TryAdd(object cacheKey, object cacheItem, TimeSpan ttl);

        /// <summary>
        /// Indica se a chave existe e está dentro do TTL.
        /// </summary>
        bool Exists(object cacheKey);

        /// <summary>
        /// Redefine o TTL de uma chave existente. Retorna <c>false</c> se a chave
        /// não existe ou já expirou.
        /// </summary>
        bool TryExpire(object cacheKey, TimeSpan ttl);
    }
}
