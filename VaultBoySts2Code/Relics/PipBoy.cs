using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;

namespace VaultBoySts2.VaultBoySts2Code.Relics;

public sealed class PipBoy:VaultBoySts2Relic {
    
    public override RelicRarity Rarity=>RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars=>[
        
        new PowerVar<DexterityPower>(1),
        new PowerVar<StrengthPower>(1)
        
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips=>[
        
        HoverTipFactory.FromPower<DexterityPower>(),
        HoverTipFactory.FromPower<StrengthPower>()
        
    ];

    public override async Task AfterRoomEntered(AbstractRoom room) {
        
        if(room is not CombatRoom) {
            
            return;
            
        }

        Flash();

        await PowerCmd.Apply<DexterityPower>(new ThrowingPlayerChoiceContext(),Owner.Creature,DynamicVars.Dexterity.BaseValue,Owner.Creature,null);

        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(),Owner.Creature,DynamicVars.Strength.BaseValue,Owner.Creature,null);
        
    }
    
}