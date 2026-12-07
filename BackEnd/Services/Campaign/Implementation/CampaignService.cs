using BackEnd.DTOs.Campaign;
using BackEnd.Entities.Campaign;
using BackEnd.Entities.Auth;
using BackEnd.ErrorHandling;
using BackEnd.Services.Campaign.Interface;
using BackEnd.Services.Character.Interface;
using BackEnd.Services.Auth;
using Microsoft.AspNetCore.Components.Forms;
using System.Linq;
using System.Runtime.InteropServices;
using BackEnd.Services.Auth.Interface;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using BackEnd.Services.CharacterCampaign.Interface;
using BackEnd.Services.Level;

namespace BackEnd.Services.Campaign.Implementation
{
    public class CampaignService : ICampaignService
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly ICharacterRepository _characterRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICharacterCampaignRepository _characterCampaignRepository;
        public CampaignService(ICampaignRepository campaignRepository,
            ICharacterRepository characterRepository,
            IUserRepository userRepository,
            ICharacterCampaignRepository characterCampaignRepository)
        {
            _campaignRepository = campaignRepository;
            _characterRepository = characterRepository;
            _userRepository = userRepository;
            _characterCampaignRepository = characterCampaignRepository;
        }

        public async Task<Result<ActiveCampaignListResponse>> GetActiveCampaignsForUserAsync(Guid userID)
        {
            return null;
        }

        public async Task<Result<ActiveCampaignListItem>> CreateCampaignAsync(CreateCampaignRequest request, Guid userID)
        {
            var user = await _userRepository.GetByIdAsync(userID);
            if (user == null)
                return Result<ActiveCampaignListItem>.Fail(ErrorType.NotFound, "No user found.");

            var existingCampaigns = await _campaignRepository.GetByDMAsync(userID);

            request.Name =
                request.Name
                + "-"
                + (existingCampaigns.Count + 1).ToString();

            var newCampaign = new BackEnd.Entities.Campaign.Campaign
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                DungeonMasterID = userID,
                IsActive = true,
                IsEnded = false,
                CreatedAt = DateTime.UtcNow
            };
            var createdCampaign = await _campaignRepository.AddAsync(newCampaign);

            var response = new ActiveCampaignListItem
            {
                Id = createdCampaign.Id,
                Name = createdCampaign.Name,
                DungeonMasterName = user.Username,
                DungeonMasterID = createdCampaign.DungeonMasterID,
                CreatedAt = createdCampaign.CreatedAt,
                PlayerLevel = 0,
                AveragePlayerLevel = 0,
                NumberOfPlayers = 0,
                IsDungeonMaster = true
            };
            return Result<ActiveCampaignListItem>.Ok(response);
        }

        public async Task<Result<BackEnd.Entities.Campaign.Campaign>> GetCampaignForUserAsync(Guid campaignID, Guid userID, bool requireDungeonMaster = false)
        {
            var campaign = await _campaignRepository.GetByIdAsync(campaignID);
            var isDungeonMaster = campaign != null && campaign.DungeonMasterID == userID;

            if (campaign == null
                || (!isDungeonMaster
                    && !await _characterCampaignRepository.UserHasCharacterInCampaignAsync(userID, campaignID)))
                return Result<BackEnd.Entities.Campaign.Campaign>.Fail(ErrorType.NotFound, "Campaign not found.");

            if (requireDungeonMaster && !isDungeonMaster)
                return Result<BackEnd.Entities.Campaign.Campaign>.Fail(ErrorType.Forbidden, "Only the dungeon master can do this.");

            return Result<BackEnd.Entities.Campaign.Campaign>.Ok(campaign);
        }
    }
}
