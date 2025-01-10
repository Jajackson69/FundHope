public class RecommendationService
{
    private readonly List<UserItemInteraction> _interactions;

    public RecommendationService(List<UserItemInteraction> interactions)
    {
        _interactions = interactions;
    }

  
}
