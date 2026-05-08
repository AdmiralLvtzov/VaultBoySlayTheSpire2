using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using VaultBoySts2.VaultBoySts2Code.Character;

namespace VaultBoySts2.VaultBoySts2Code.Cards.Basic;

[Pool(typeof(IroncladCardPool))]
public class VaultBoyStimpak:VaultBoySts2Card {
    
    public VaultBoyStimpak():base(1,CardType.Skill,CardRarity.Basic,TargetType.Self) {
        
        WithVars(new HealVar(5));
        WithKeywords(CardKeyword.Exhaust);
        
    }

    public override bool CanBeGeneratedInCombat=>true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext,CardPlay play) {
        
        await CreatureCmd.TriggerAnim(Owner.Creature,"Cast",Owner.Character.CastAnimDelay);
        await CreatureCmd.Heal(Owner.Creature,DynamicVars.Heal.BaseValue);
        
    }

    protected override void OnUpgrade() {
        
        DynamicVars.Heal.UpgradeValueBy(2);
        
    }
    
}