using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.PotionPools;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;
using VaultBoySts2.VaultBoySts2Code.Cards.Basic;
using VaultBoySts2.VaultBoySts2Code.Extensions;
using VaultBoySts2.VaultBoySts2Code.Relics;

namespace VaultBoySts2.VaultBoySts2Code.Character;

public class VaultBoySts2:PlaceholderCharacterModel {
    
    public const string CharacterId="VaultBoy";
    public override string PlaceholderID=>"ironclad";
    
    public static readonly Color Color=new("36538b");
    public override Color NameColor=>new("ebc852");
    
    public override CharacterGender Gender=>CharacterGender.Masculine;
    
    public override int StartingHp=>76;
    
    public override IEnumerable<CardModel> StartingDeck=>[
        ModelDb.Card<VaultBoyStrike>(),
        ModelDb.Card<VaultBoyStrike>(),
        ModelDb.Card<VaultBoyStrike>(),
        ModelDb.Card<VaultBoyStrike>(),
        ModelDb.Card<VaultBoyDefend>(),
        ModelDb.Card<VaultBoyDefend>(),
        ModelDb.Card<VaultBoyDefend>(),
        ModelDb.Card<VaultBoyDefend>(),
        ModelDb.Card<VaultBoyAim>(),
        ModelDb.Card<VaultBoyStimpak>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics=>[
        ModelDb.Relic<PipBoy>()
    ];
    
    public override CardPoolModel CardPool=>ModelDb.CardPool<IroncladCardPool>();
    public override RelicPoolModel RelicPool=>ModelDb.RelicPool<IroncladRelicPool>();
    public override PotionPoolModel PotionPool=>ModelDb.PotionPool<IroncladPotionPool>();
    
    public override NCreatureVisuals? CreateCustomVisuals() {
        
        return GodotUtils.CreatureVisualsFromImage("character/VaultBoy.png".ImagePath());
        
    }
    
    public override string CustomIconTexturePath=>"VaultBoyAvatar.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath=>"VaultBoy.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath=>"VaultBoy.png".CharacterUiPath();
    public override string CustomMapMarkerPath=>"VaultBoyAvatar.png".CharacterUiPath();
    
}