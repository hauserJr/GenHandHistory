namespace GenHandHistory.Models
{
    public class ActionBuilderViewModel
    {
        // 用於產生唯一 ID 的前綴，例如 "preflop", "flop"
        public string Prefix { get; set; }
        // 要綁定的主 Model 屬性名稱，例如 "PreflopActions", "FlopActions"
        public string TargetProperty { get; set; }
    }
}
