using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GenHandHistory.Models
{
    public class PokerSetupViewModel
    {
        [Display(Name = "小盲 (Small Blind)")]
        [Required(ErrorMessage = "請輸入小盲")]
        [Range(0.5, int.MaxValue, ErrorMessage = "數值不能為負數")]

        public decimal SmallBlind { get; set; } = 0.5M;

        [Display(Name = "大盲 (Big Blind)")]
        [Required(ErrorMessage = "請輸入大盲")]
        [Range(1, int.MaxValue, ErrorMessage = "數值不能為負數")]
        public decimal BigBlind { get; set; } = 1M;

        [Display(Name = "大盲前注 (Big Blind Ante)")]
        [Range(0, int.MaxValue, ErrorMessage = "數值不能為負數")]
        public decimal? BigBlindAnte { get; set; } // 可為空值

        [Display(Name = "Hero 位置")]
        [Required(ErrorMessage = "請選擇 Hero 的位置")]
        public string? HeroPosition { get; set; }

        [Display(Name = "Player 位置")]
        [Required(ErrorMessage = "請選擇 Player 的位置")]
        public string? PlayerPosition { get; set; }

        [Display(Name = "Hero 籌碼數量")]
        [Required(ErrorMessage = "請輸入 Hero 的籌碼數量")]
        [Range(1, int.MaxValue, ErrorMessage = "籌碼數量必須大於 0")]
        public int HeroStack { get; set; }

        [Display(Name = "Player 籌碼數量")]
        [Required(ErrorMessage = "請輸入 Player 的籌碼數量")]
        [Range(1, int.MaxValue, ErrorMessage = "籌碼數量必須大於 0")]
        public int PlayerStack { get; set; }

        [Display(Name = "Hero 手牌")]
        [Required(ErrorMessage = "請輸入 Hero 的手牌")]
        // 這個正規表示式驗證兩張牌的格式，例如 "As Kd" 或 "AcKc"
        // 格式為: [點數][花色][可選空格][點數][花色]，不區分大小寫
        [RegularExpression(@"^([2-9AKQJTaqkjt][SHDCshdc])\s?([2-9AKQJTaqkjt][SHDCshdc])$", ErrorMessage = "格式錯誤，請輸入兩張牌，例如：As Kd")]
        public string HeroHand { get; set; }

        // 用於存放下拉選單選項
        public List<SelectListItem> PokerPositions { get; set; } = new List<SelectListItem>();




        [Display(Name = "翻牌 (Flop)")]
        [Required(ErrorMessage = "請輸入三張翻牌")]
        // 這個正規表示式驗證三張牌的格式，例如 "As Kd Qc"
        [RegularExpression(@"^([2-9AKQJTaqkjt][SHDCshdc])\s?([2-9AKQJTaqkjt][SHDCshdc])\s?([2-9AKQJTaqkjt][SHDCshdc])$", ErrorMessage = "格式錯誤，請輸入三張牌，例如：Ah Kh Qh")]
        public string FlopCards { get; set; }

        [Display(Name = "轉牌 (Turn)")]
        [Required(ErrorMessage = "請輸入一張轉牌")]
        // 這個正規表示式驗證三張牌的格式，例如 "As Kd Qc"
        [RegularExpression(@"^([2-9AKQJTaqkjt][SHDCshdc])$", ErrorMessage = "格式錯誤，請輸入一張牌，例如：Ah")]
        public string TurnCards { get; set; }

        [Display(Name = "河牌 (River)")]
        [Required(ErrorMessage = "請輸入一張河牌")]
        // 這個正規表示式驗證三張牌的格式，例如 "As Kd Qc"
        [RegularExpression(@"^([2-9AKQJTaqkjt][SHDCshdc])$", ErrorMessage = "格式錯誤，請輸入一張牌，例如：Ah")]
        public string RiverCards { get; set; }


        // 原有的翻前行動線
        public string? PreflopActions { get; set; }

        // 新增：翻牌圈行動線
        [Display(Name = "翻牌圈行動線")]
        public string? FlopActions { get; set; }

        // 新增：轉牌圈行動線
        [Display(Name = "轉牌圈行動線")]
        public string? TurnActions { get; set; }

        // 新增：河牌圈行動線
        [Display(Name = "河牌圈行動線")]
        public string? RiverActions { get; set; }

        public List<PlayerViewModel> Players { get; set; } = new();

    }

    // Models/PlayerViewModel.cs
    public class PlayerViewModel
    {
        public string Position { get; set; }
        public decimal Stack { get; set; }
    }
}
