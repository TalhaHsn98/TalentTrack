namespace TalentTrack.Application.DTOs.Placement;

public class UpdatePlacementDto
{
    public int TraineeId { get; set; }

    public string PlacementCompany { get; set; } = string.Empty;

    public decimal Package { get; set; }
}