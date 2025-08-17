using Dapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.MySqlObjects;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Apex
{
    internal class MySqlRepository : IMySqlRepository
    {
        private readonly IDbConnection _connection;

        public MySqlRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<Dictionary<string, int>> GetAccountIdsDictionaryAsync()
        {
            const string query =
                @"SELECT
	                 m.account_id
                    ,u.username
                FROM apex.user_account_map m
                inner join apex.users u on m.user_id = u.user_id;";
            var queryResult = await _connection.QueryAsync(query);
            var result = queryResult.Select(e => new
            {
                Id = (int)e.account_id,
                AccountName = (string)e.username
            }).ToList();

            var dictionary = new Dictionary<string, int>();
            foreach (var r in result)
            {
                if (dictionary.ContainsKey(r.AccountName)) continue;

                dictionary.Add(r.AccountName, r.Id);
            }
            return dictionary;
        }

        public async Task<Dictionary<int, string>> GetUsernamesDictionaryAsync()
        {
            const string query =
                @"SELECT
	                 m.account_id
                    ,u.username
                FROM apex.user_account_map m
                inner join apex.users u on m.user_id = u.user_id;";
            var queryResult = await _connection.QueryAsync(query);
            var result = queryResult.Select(e => new
            {
                Id = (int)e.account_id,
                AccountName = (string)e.username
            }).ToList();

            var dictionary = new Dictionary<int, string>();
            foreach (var r in result)
            {
                if (dictionary.ContainsKey(r.Id)) continue;

                dictionary.Add(r.Id, r.AccountName);
            }
            return dictionary;
        }

        public async Task<AccountInformation> GetAccountInformationAsync(string oktaId, bool isCache = true)
        {
            const string sql =
                @"select 
                     a.loyalty_enabled
                    ,a.account_id
                    ,a.account_name
                    ,a.verification_level
                from users u
                inner join user_account_map uam on uam.oms_id = u.oms_id and uam.user_id = u.user_id
                inner join accounts a on a.oms_id = uam.oms_id and a.account_id = uam.account_id
                where u.username = @oktaId";
            var queryResult = await _connection.QueryAsync(sql, new { oktaId = oktaId });
            var result = queryResult.Select(e => new AccountInformation
            {
                AccountId = (int)e.account_id,
                AccountName = e.account_name,
                LoyaltyEnabled = e.loyalty_enabled.ToString() == "1",
                VerificationLevel = (int)e.verification_level,
            }).ToList();

            return result.FirstOrDefault();
        }

        public async Task<LoyaltyProductInformation> GetLoyaltyTokenInformationAsync()
        {
            const string sql =
                @"select 
                     c.oms_id
                    ,c.loyalty_product_id
                    ,p.symbol
                    ,c.loyalty_discount
                    ,c.is_enabled
                from operator_loyalty_configs c
                inner join products p on c.loyalty_product_id = p.product_id";
            var queryResult = await _connection.QueryAsync(sql);
            var result = queryResult.Select(e => new LoyaltyProductInformation
            {
                OmsId = (int)e.oms_id,
                ProductId = (int)e.loyalty_product_id,
                Symbol = e.symbol,
                Discount = e.loyalty_discount,
                IsEnabled = e.is_enabled.ToString() == "1",
            }).ToList();

            return result.FirstOrDefault();
        }

        public async Task<List<Position>> GetAccountPositionsAsync(int accountId)
        {
            const string query =
                @"SELECT 
	                 t.account_id
	                ,a.account_name
                    ,t.product_id
                    ,p.symbol
                    ,sum(t.credit_amount) credit
                    ,sum(t.debit_amount) debit
                    ,sum(t.credit_amount) - sum(t.debit_amount) amount
                FROM apex.account_transactions t
                inner join apex.products p on t.product_id = p.product_id
                inner join apex.accounts a on t.account_id = a.account_id
                where a.account_id = @accountId
                group by account_id, account_name, product_id
                order by account_id";
            var queryResult = await _connection.QueryAsync(query, new { accountId });
            var result = queryResult.Select(e => new Position
            {
                AccountId = (int)e.account_id,
                AccountName = e.account_name,
                ProductId = (int)e.product_id,
                Symbol = e.symbol,
                CreditAmount = (decimal)e.credit,
                DebitAmount = (decimal)e.debit,
                Amount = (decimal)e.amount
            }).ToList();
            return result;
        }

        public async Task<List<Instrument>> GetInstrumentsAsync()
        {
            const string query =
                @"select
	                 i.instrument_id
                    ,p1.product_id 'product_1_id'
                    ,p1.symbol 'product_1_symbol'
                    ,p2.product_id 'product_2_id'
                    ,p2.symbol 'product_2_symbol'
                    ,i.symbol
                from instruments i
                inner join products p1 on i.product_1_id = p1.product_id
                inner join products p2 on i.product_2_id = p2.product_id
                where i.is_disabled = 0";
            var queryResult = await _connection.QueryAsync(query);
            var result = queryResult.Select(e => new Instrument
            {
                Id = (int)e.instrument_id,
                Product1Id = (int)e.product_1_id,
                Product1Symbol = e.product_1_symbol,
                Product2Id = (int)e.product_2_id,
                Product2Symbol = e.product_2_symbol,
                Symbol = e.symbol
            }).ToList();
            return result;
        }
    }
}
