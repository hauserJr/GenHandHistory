using GenHandHistory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GenHandHistory.Controllers
{
    public class HandHistoryController : Controller
    {
        public IActionResult Index()
        {
            var model = new PokerSetupViewModel
            {
                PokerPositions = GetEightHandedPositions()
            };
            return View(model);
        }

       

        // 輔助方法：取得八人桌的位置選項
        private List<SelectListItem> GetEightHandedPositions()
        {
            var positionMap = PositionMap();
            var selectListItem = new List<SelectListItem>();
            foreach (var item in positionMap)
            {
                var kv = item.Value.Split(",");
                selectListItem.Add(new SelectListItem()
                {
                    Text = $"{kv.FirstOrDefault()} ({kv.LastOrDefault()})",
                    Value = item.Value,
                });
            }

            return selectListItem;
        }

        private Dictionary<int, string> PositionMap()
        {
            var map = new Dictionary<int, string>();

            map.Add(1, "UTG,Under the Gun");
            map.Add(2, "UTG+1,UTG+1");
            map.Add(3, "MP,Middle Position");
            map.Add(4, "LJ,Lojack");
            map.Add(5, "HJ,Hijack");
            map.Add(6, "CO,Cutoff");
            map.Add(7, "BTN,Button");
            map.Add(8, "SB,Small Blind");
            map.Add(9, "BB,Big Blind");

            return map;
        }
    }
}
