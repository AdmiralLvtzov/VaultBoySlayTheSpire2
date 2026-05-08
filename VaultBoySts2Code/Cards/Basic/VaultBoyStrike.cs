using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using VaultBoySts2.VaultBoySts2Code.Character;

namespace VaultBoySts2.VaultBoySts2Code.Cards.Basic;

[Pool(typeof(IroncladCardPool))]
public class VaultBoyStrike:VaultBoySts2Card {
    
    public VaultBoyStrike():base(1,CardType.Attack,CardRarity.Basic,TargetType.AnyEnemy) {
        
        WithDamage(6);
        WithTags(CardTag.Strike);
        
    }
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext,CardPlay play) {
        
        await CommonActions.CardAttack(this,play.Target).Execute(choiceContext);
        
    }

    protected override void OnUpgrade() {
        
        DynamicVars.Damage.UpgradeValueBy(3);
        
    }
    
}