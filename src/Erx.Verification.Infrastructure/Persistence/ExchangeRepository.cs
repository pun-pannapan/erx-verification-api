using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models;
using Erx.Verification.Infrastructure.Options;
using FluentValidation;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using Serilog;
using System.Collections.Generic;

namespace Erx.Verification.Infrastructure.Persistence
{
    internal class ExchangeRepository<TEntity> :
        CosmosRepository<TEntity>,
        IExchangeRepository<TEntity> where TEntity : IBaseModel
    {
        public ExchangeRepository(
            CosmosClient cosmosClient,
            IOptions<CosmosDbOption> cosmosDbOption,
            IEnumerable<IValidator<TEntity>> validators,
            ILogger logger) :
            base(cosmosClient, cosmosDbOption, validators, logger)
        {
        }

        protected override string DatabaseName => "exchange";
    }
}
