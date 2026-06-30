using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Text.Json.Serialization;

[Table("lichsutratu")]
public class SearchHistoryModel : BaseModel
{
    [PrimaryKey("id", true)]
    public long Id { get; set; }

    [Column("user_id")]
    public long UserId { get; set; }

    [Column("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;


    [Column("word")]
    public string Word { get; set; }

    [Column("type")]
    public string Type { get; set; }

    [Column("brief_definition")]
    public string BriefDefinition { get; set; }

    [Column("brief_definition_quiz")]
    public string BriefDefinitionQuiz { get; set; }

    [JsonIgnore]
    public bool IsSelectedForDeletion { get; set; } = false;
}
