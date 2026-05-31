using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.GameContent;

namespace Sextant.Tool
{
    internal class ItemSextant : Item
    {       
        public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handling)
        {
            handling = EnumHandHandling.Handled;
        }
        public override bool OnHeldInteractStep(float secondsUsed, ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel)
        {
            if (byEntity.World is IClientWorldAccessor world)
            {
                if (world.Player is IClientPlayer clientPlayer)
                {
                    if (api is ICoreClientAPI clientApi)
                    {
                        decimal degree = 180 - (decimal)float.RadiansToDegrees(clientPlayer.CameraPitch);
                        decimal deg = decimal.Truncate(degree);
                        decimal min = decimal.Truncate((degree - deg) * 60);
                        //if (deg > 0)
                        //{
                            clientApi.TriggerIngameError(this, "degree", Lang.Get($"{deg:F0}\u00B0 {min:F0}\u2032"));   
                        //} else
                        //{  
                        //    clientApi.TriggerIngameError(this, "degree", Lang.Get($"{deg:F0}\u00B0 {min:F0}\u2032 {degree}"));   
                        //}
                    }
                }
            }
            return true;
        }
    }    
}
