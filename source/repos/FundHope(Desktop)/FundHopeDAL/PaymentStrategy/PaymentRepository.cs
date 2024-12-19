using System;
using System.Data;
using System.Data.SqlClient;
using FundHopeShared.Campaign;

namespace FundHopeDAL.PaymentStrategy
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly string _connectionString;

        public PaymentRepository()
        {
            _connectionString = ConnectionStringProvider.GetConnectionString();
        }

        public void UpdateCampaignAmountRaised(int campaignId, decimal amount)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        UPDATE Campaigns 
                        SET AmountRaised = AmountRaised + @Amount 
                        WHERE Id = @CampaignId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CampaignId", campaignId);
                        command.Parameters.AddWithValue("@Amount", amount);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception or rethrow
                Console.WriteLine($"Error updating campaign: {ex.Message}");
                throw;
            }
        }

        public void AddContribution(Contribution contribution)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO Contributions 
                        (CampaignId, UserId, Amount, ContributionDate) 
                        VALUES 
                        (@CampaignId, @UserId, @Amount, @ContributionDate)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CampaignId", contribution.CampaignId);
                        command.Parameters.AddWithValue("@UserId", contribution.UserId);
                        command.Parameters.AddWithValue("@Amount", contribution.Amount);
                        command.Parameters.AddWithValue("@ContributionDate", contribution.ContributionDate);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding contribution: {ex.Message}");
                throw;
            }
        }
    }
}
