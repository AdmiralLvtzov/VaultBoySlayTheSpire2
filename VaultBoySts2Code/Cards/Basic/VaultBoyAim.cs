using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using VaultBoySts2.VaultBoySts2Code.Character;

namespace VaultBoySts2.VaultBoySts2Code.Cards.Basic;

[Pool(typeof(IroncladCardPool))]
public class VaultBoyAim:VaultBoySts2Card {
    
    public VaultBoyAim():base(1,CardType.Skill,CardRarity.Basic,TargetType.Self) {
        
        WithVars(new PowerVar<VigorPower>(6));
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext,CardPlay play) {
        
        await CreatureCmd.TriggerAnim(Owner.Creature,"Cast",Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<VigorPower>(choiceContext,Owner.Creature,DynamicVars["VigorPower"].IntValue,Owner.Creature,this);
        
    }

    protected override void OnUpgrade() {
        
        EnergyCost.UpgradeBy(-1);
        
    }
    
}