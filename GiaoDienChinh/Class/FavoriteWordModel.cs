using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Text.Json.Serialization;

[Table("tuyeuthich")]
public class FavoriteWordModel : BaseModel
{
    [PrimaryKey("id", true)]
    public long Id { get; set; }

    [Column("word")]
    public string Word { get; set; }

    [Column("type")]
    public string Type { get; set; }

    [Column("brief_definition")]
    public string BriefDefinition { get; set; }

    [Column("user_id")]
    public long UserId { get; set; }

    [Column("created_at")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public bool IsSelectedForDeletion { get; set; } = false;
}
