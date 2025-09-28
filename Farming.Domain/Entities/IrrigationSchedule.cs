using System;

namespace Farming.Domain.Entities;

public class IrrigationSchedule
{
    public int Id { get; set; }
    public int CropId { get; set; }
    public Crop Crop { get; set; }
    public DateTime ScheduledTime { get; set; }
    public int DurationMinutes { get; set; }
}