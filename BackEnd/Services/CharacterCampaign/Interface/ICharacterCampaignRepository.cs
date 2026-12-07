namespace BackEnd.Services.CharacterCampaign.Interface
{
    public interface ICharacterCampaignRepository
    {
        Task<List<Entities.Character.CharacterCampaign>> GetByCampaignAsync(Guid campaignId);
        Task<bool> UserHasCharacterInCampaignAsync(Guid userId, Guid campaignId); // is the user a player in this campaign
    }
}
