using System;

namespace Core.Entities;

public class RestaurantImage : BaseEntity
{
    public required string ImageUrl { get; set; }

    public required int RestaurantId { get; set; }
    public required Restaurant Restaurant { get; set; }
}
