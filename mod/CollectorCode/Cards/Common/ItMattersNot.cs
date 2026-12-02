using BaseLib.Utils;
using Collector.CollectorCode.Cards.Token;
using Collector.CollectorCode.Core;
using Downfall.DownfallCode.Artists;
using Downfall.DownfallCode.Commands;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
namespace Collector.CollectorCode.Cards.Common;

[Pool(typeof(CollectorCardPool))]
public class ItMattersNot : CollectorCardModel
{
    public ItMattersNot() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        //WithKeyword(CollectorKeyword.Pyre);
        WithBlock(10, 4);
        WithCardTip<Ember>();
        WithUpgradedCardTip<Ember>();
    }

    protected override Artist Artist => Artist.Get<Opal>();
    
    //private CardModel? PyredCard { get; set; }
    
    protected override async Task OnPlayInternal(PlayerChoiceContext ctx, CardPlay cardPlay)
    {
        if (CombatState == null) return;
        //if (await PyreCmd.Pyre(ctx, this) == null) return;
        
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1);
        var selected = (await CardSelectCmd.FromHand(ctx, Owner, prefs, e => e != this, this)).FirstOrDefault();
        
        if (selected != null && selected.EnergyCost.GetAmountToSpend() > 0)
        {
            var e = await CardCmd.TransformTo<Ember>(selected);
            if (e != null)
            {
                Upgrades((Ember)e.Value.cardAdded, selected.EnergyCost.GetAmountToSpend());
            }
        }
        else
        {
            await DownfallCardCmd.GiveCard<Ember>(cardPlay.Player, PileType.Hand);
        }
        await CommonActions.CardBlock(this, cardPlay);
    }
    
    private static void Upgrades(Ember obj, int times)
    { 
        DownfallCardCmd.ForceUpgrade(obj, times);
    }
}