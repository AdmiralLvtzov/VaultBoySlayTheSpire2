using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using VaultBoySts2.VaultBoySts2Code.Character;

namespace VaultBoySts2.VaultBoySts2Code.Cards.Basic;

[Pool(typeof(IroncladCardPool))]
public class VaultBoyDefend:VaultBoySts2Card {
    
    public VaultBoyDefend():base(1,CardType.Skill,CardRarity.Basic,TargetType.Self) {
        
        WithBlock(5);
        WithTags(CardTag.Defend);
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext,CardPlay play) {
        
        await CommonActions.CardBlock(this,play);
        
    }

    protected override void OnUpgrade() {
        
        DynamicVars["Block"].UpgradeValueBy(3);
        
    }
    
}