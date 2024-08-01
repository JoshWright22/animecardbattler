using System;
using Kryz.CharacterStats;
using UnityEngine;
using Random = UnityEngine.Random;

[System.Serializable]
public abstract class Card
{
    public enum CardType
    {
        Random,
        None,
        Strelitzia,
        ZeroTwo,
        Tsuyu,
        Nezuko,
        RemiliaScarlet,
        MayoiHachikuji,
        Wiz,
        AiHayasaka,
        MikuNakano,
        AiHoshino,
        Hitagi,
        Malty,
        EzraScarlet,
        TutorialGirl,
        Asuna,
        ShokoNishimiya,
        CC,
        Megumin,
        Aqua,
        Holo,
        Ochaco,
        Raphtalia,
        Mai,
        YukinoYukinos,
        Roxy,
        Ichigo,
        Astolfo,
        YunoGasai,
        KurumiTokisaki,
        Bocchi,
        Momo,
        HistoriaReiss,
        Ryo,
        Emilia,
        Lucy,
        AkenoHimejima,
        TaigaAisaka,
        Satsuki,
        Shinobu,
        Toga,
        Esdeath,
        Darkness,
        NicoRobin,
        Robin,
        Chika,
        Tohru,
        Rin,
        Artoria,
        YokoLittner,
        Kurisu,
        Albedo,
        Rebecca,
        Kaguya,
        Miku,
        Mikasa,
        Nami,
        Asuka,
        Ram,
        SailorMoon,
        Kanna,
        RyukoMatoi,
        Rem,
        Rias,
        Hinata,
        Rei,
        NobaraKugisaki
    }

    public static CardType[] rankOne = {
        CardType.ZeroTwo,
        CardType.Tsuyu,
        CardType.Nezuko,
        CardType.RemiliaScarlet,
        CardType.MayoiHachikuji,
        CardType.Wiz,
        CardType.AiHayasaka,
        CardType.MikuNakano,
        CardType.AiHoshino,
        CardType.Hitagi,
        CardType.Malty,
        CardType.EzraScarlet,
        CardType.TutorialGirl
    };
    public static CardType[] rankTwo = {
        CardType.Asuna,
        CardType.ShokoNishimiya,
        CardType.CC,
        CardType.Megumin,
        CardType.Aqua,
        CardType.Holo,
        CardType.Ochaco,
        CardType.Raphtalia,
        CardType.Mai,
        CardType.YukinoYukinos,
        CardType.Roxy,
        CardType.Ichigo
    };
    public static CardType[] rankThree = {
        CardType.Astolfo,
        CardType.YunoGasai,
        CardType.KurumiTokisaki,
        CardType.Bocchi,
        CardType.Momo,
        CardType.HistoriaReiss,
        CardType.Ryo,
        CardType.Emilia,
        CardType.Lucy,
        CardType.AkenoHimejima,
        CardType.TaigaAisaka,
        CardType.Satsuki,
        CardType.Shinobu
    };
    public static CardType[] rankFour = {
        CardType.Toga,
        CardType.Esdeath,
        CardType.Darkness,
        CardType.NicoRobin,
        CardType.Chika,
        CardType.Tohru,
        CardType.Rin,
        CardType.Artoria,
        CardType.YokoLittner,
        CardType.Kurisu,
        CardType.Albedo,
        CardType.Rebecca
    };
    public static CardType[] rankFive = {
        CardType.Kaguya,
        CardType.Miku,
        CardType.Mikasa,
        CardType.Nami,
        CardType.Asuka,
        CardType.Ram,
        CardType.SailorMoon,
        CardType.Kanna,
        CardType.RyukoMatoi,
        CardType.Rem,
        CardType.Rias,
        CardType.Hinata,
        CardType.Rei,
        CardType.NobaraKugisaki
    };

    public static Card Create(CardType cardType)
    {
        if (cardType == CardType.Random)
        {
            Array values = Enum.GetValues(typeof(CardType));
            System.Random random = new System.Random();
            CardType randomCardType = (CardType)values.GetValue(random.Next(values.Length));
            while (randomCardType == CardType.None || randomCardType == CardType.Random)
            {
                randomCardType = (CardType)values.GetValue(random.Next(values.Length));
            }
            cardType = randomCardType;
        }

        switch (cardType)
        {
            case CardType.None: return new None();
            case CardType.Strelitzia: return new Strelitzia();
            case CardType.ZeroTwo: return new ZeroTwo();
            case CardType.Tsuyu: return new Tsuyu();
            case CardType.Nezuko: return new Nezuko();
            case CardType.RemiliaScarlet: return new RemiliaScarlet();
            case CardType.MayoiHachikuji: return new MayoiHachikuji();
            case CardType.Wiz: return new Wiz();
            case CardType.AiHayasaka: return new AiHayasaka();
            case CardType.MikuNakano: return new MikuNakano();
            case CardType.AiHoshino: return new AiHoshino();
            case CardType.Hitagi: return new Hitagi();
            case CardType.Malty: return new Malty();
            case CardType.EzraScarlet: return new EzraScarlet();
            case CardType.TutorialGirl: return new TutorialGirl();
            case CardType.Asuna: return new Asuna();
            case CardType.ShokoNishimiya: return new ShokoNishimiya();
            case CardType.CC: return new CC();
            case CardType.Megumin: return new Megumin();
            case CardType.Aqua: return new Aqua();
            case CardType.Holo: return new Holo();
            case CardType.Ochaco: return new Ochaco();
            case CardType.Raphtalia: return new Raphtalia();
            case CardType.Mai: return new Mai();
            case CardType.YukinoYukinos: return new YukinoYukinos();
            case CardType.Roxy: return new Roxy();
            case CardType.Ichigo: return new Ichigo();
            case CardType.Astolfo: return new Astolfo();
            case CardType.YunoGasai: return new YunoGasai();
            case CardType.KurumiTokisaki: return new KurumiTokisaki();
            case CardType.Bocchi: return new Bocchi();
            case CardType.Momo: return new Momo();
            case CardType.HistoriaReiss: return new HistoriaReiss();
            case CardType.Ryo: return new Ryo();
            case CardType.Emilia: return new Emilia();
            case CardType.Lucy: return new Lucy();
            case CardType.AkenoHimejima: return new AkenoHimejima();
            case CardType.TaigaAisaka: return new TaigaAisaka();
            case CardType.Satsuki: return new Satsuki();
            case CardType.Shinobu: return new Shinobu();
            case CardType.Toga: return new Toga();
            case CardType.Esdeath: return new Esdeath();
            case CardType.Darkness: return new Darkness();
            case CardType.NicoRobin: return new NicoRobin();
            case CardType.Chika: return new Chika();
            case CardType.Tohru: return new Tohru();
            case CardType.Rin: return new Rin();
            case CardType.Artoria: return new Artoria();
            case CardType.YokoLittner: return new YokoLittner();
            case CardType.Kurisu: return new Kurisu();
            case CardType.Albedo: return new Albedo();
            case CardType.Rebecca: return new Rebecca();
            case CardType.Kaguya: return new Kaguya();
            case CardType.Miku: return new Miku();
            case CardType.Mikasa: return new Mikasa();
            case CardType.Nami: return new Nami();
            case CardType.Asuka: return new Asuka();
            case CardType.Ram: return new Ram();
            case CardType.SailorMoon: return new SailorMoon();
            case CardType.Kanna: return new Kanna();
            case CardType.RyukoMatoi: return new RyukoMatoi();
            case CardType.Rem: return new Rem();
            case CardType.Rias: return new Rias();
            case CardType.Hinata: return new Hinata();
            case CardType.Rei: return new Rei();
            case CardType.NobaraKugisaki: return new NobaraKugisaki();
            default: throw new ArgumentOutOfRangeException();
        }
    }

    public static Card CreateRank(int rank)
    {
        switch (rank)
        {
            case 1: return Card.Create(rankOne[Random.Range(0, rankOne.Length)]);
            case 2: return Card.Create(rankTwo[Random.Range(0, rankTwo.Length)]);
            case 3: return Card.Create(rankThree[Random.Range(0, rankThree.Length)]);
            case 4: return Card.Create(rankFour[Random.Range(0, rankFour.Length)]);
            case 5: return Card.Create(rankFive[Random.Range(0, rankFive.Length)]);
            default: return Card.Create(rankFive[Random.Range(0, rankFive.Length)]);
        }
    }

    public virtual bool IsImplimented { get { return false; } }
    public abstract CardType type { get; }
    public abstract string Name { get; }
    public abstract string DisplayName { get; }
    public abstract string DescriptionRankOne { get; }
    public virtual string DescriptionRankTwo { get; }
    public virtual string DescriptionRankThree { get; }
    public abstract int Rank { get; }
    //public abstract int imageNumber{ get; }
    public CharacterStat Damage { get; set; }
    public CharacterStat Health { get; set; }
    public CharacterStat combatDamage { get; set; }
    public CharacterStat combatHealth { get; set; }
    public Vector2Int location;
    public int level = 0;
    public int experience = 1;
    public bool canGainXP = false;
    public virtual int price { get { return 3; } }
    public virtual string promoteWithName { get { return ""; } }
    public virtual CardType promoteToName { get { return CardType.None; } }
    public void gainXP(Card card)
    {
        if (!canGainXP)
        {
            return;
        }
        experience += card.experience + (card.level * 3) + (level * 3);
        level = 0;
        while (experience >= 3)
        {
            experience -= 3;
            level += 1;
        }
        if (level >= 2)
        {
            level = 2;
            experience = 3;
            canGainXP = false;
        }
    }
    public virtual Effect[] onStart()
    {
        Debug.Log("onStart was not overridden and run on:" + Name);
        return null;
    }
    public virtual Effect[] onAttack()
    {
        Debug.Log("onAttack was not overridden and run on:" + Name);
        return null;
    }
    public virtual Effect[] onBuy()
    {
        Debug.Log("onBuy was not overridden and run on:" + Name);
        return null;
    }
    public virtual Effect[] onDeath()
    {
        Debug.Log("onDeath was not overridden and run on:" + Name);
        return null;
    }
    public virtual Effect[] onSell()
    {
        Debug.Log("onSell was not overridden and run on:" + Name);
        return null;
    }
    public virtual Effect[] onLevelup()
    {
        Debug.Log("onLevelup was not overridden and run on:" + Name);
        return null;
    }

    public string toString()
    {
        if (Name == null || Health == null || Damage == null)
        {
            return " None  0 0";
        }
        return " " + Name + " " + Damage.Value + " " + Health.Value;
    }

}

public class None : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.None; } }
    public override string Name { get { return ""; } }
    public override string DisplayName { get { return ""; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 0; } }
    public override string promoteWithName { get { return ""; } }
    //public override int imageNumber{ get { return 0; } }
    public override CardType promoteToName { get { return CardType.None; } }
    public None()
    {
        canGainXP = false;
    }

}

public class ZeroTwo : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.ZeroTwo; } }
    public override string Name { get { return "Second Girl"; } }
    public override string DisplayName { get { return "Two Zero"; } }
    public override string DescriptionRankOne { get { return "<b>On Attack</b>: Deal 4 damage to <sprite name=\"ArrowTop\"><sprite name=\"ArrowTop\">"; } }
    public override string DescriptionRankTwo { get { return "<b>On Attack</b>: Deal 8 damage to <sprite name=\"ArrowTop\"><sprite name=\"ArrowTop\">"; } }
    public override string DescriptionRankThree { get { return "<b>On Attack</b>: Deal 16 damage to <sprite name=\"ArrowTop\"><sprite name=\"ArrowTop\">"; } }
    public override int Rank { get { return 1; } }
    public ZeroTwo()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(2);
        this.Health = new CharacterStat(2);
        this.combatDamage = new CharacterStat(2);
        this.combatHealth = new CharacterStat(2);
    }

    public override Effect[] onAttack()
    {
        Effect[] effects = new Effect[1];
        if(this.level == 0)
        {
            effects[0] = new Effect
            {
                direction = new Vector2Int(2, 0),
                combatDamage = new StatModifier(-4, StatModType.Flat)
            };
            return effects;
        }else if(this.level == 1)
        {
            effects[0] = new Effect
            {
                direction = new Vector2Int(2, 0),
                combatDamage = new StatModifier(-8, StatModType.Flat)
            };
            return effects;
        }else if(this.level == 2)
        {
            effects[0] = new Effect
            {
                direction = new Vector2Int(2, 0),
                combatDamage = new StatModifier(-16, StatModType.Flat)
            };
            return effects;
        }else
        {
            throw new Exception("IncorrectRankException");
        }
    }
}

public class Tsuyu : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Tsuyu; } }
    public override string Name { get { return "Tsuyu"; } }
    public override string DisplayName { get { return "Frog Girl"; } }
    public override string DescriptionRankOne { get { return "</b>On Sell</b>: Spawn a Frog with stats equal to the best </b>Waifu</b> in the shop."; } }
    public override string DescriptionRankTwo { get { return "</b>On Sell</b>: Spawn a Frog with double the stats equal to the best </b>Waifu</b> in the shop."; } }
    public override string DescriptionRankThree { get { return "</b>On Sell</b>: Spawn a Frog with triple the stats equal to the best </b>Waifu</b> in the shop."; } }
    public override int Rank { get { return 1; } }
    public Tsuyu()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }

    public override Effect[] onSell()
    {
        return null;
    }
}

public class Nezuko : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Nezuko; } }
    public override string Name { get { return "Nezuko"; } }
    public override string DisplayName { get { return "Basket"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Nezuko()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class RemiliaScarlet : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.RemiliaScarlet; } }
    public override string Name { get { return "RemiliaScarlet"; } }
    public override string DisplayName { get { return "Vampy"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public RemiliaScarlet()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class MayoiHachikuji : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.MayoiHachikuji; } }
    public override string Name { get { return "MayoiHachikuji"; } }
    public override string DisplayName { get { return "Subaru"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public MayoiHachikuji()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Wiz : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Wiz; } }
    public override string Name { get { return "Wiz"; } }
    public override string DisplayName { get { return "Wizard"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Wiz()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class AiHayasaka : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.AiHayasaka; } }
    public override string Name { get { return "AiHayasaka"; } }
    public override string DisplayName { get { return "Camo Maid"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public AiHayasaka()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class MikuNakano : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.MikuNakano; } }
    public override string Name { get { return "MikuNakano"; } }
    public override string DisplayName { get { return "Five - Two"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public MikuNakano()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class AiHoshino : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.AiHoshino; } }
    public override string Name { get { return "AiHoshino"; } }
    public override string DisplayName { get { return "Pop Star"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public AiHoshino()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Hitagi : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Hitagi; } }
    public override string Name { get { return "Hitagi"; } }
    public override string DisplayName { get { return "Staples"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Hitagi()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class EzraScarlet : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.EzraScarlet; } }
    public override string Name { get { return "EzraScarlet"; } }
    public override string DisplayName { get { return "Malt"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public EzraScarlet()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Malty : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Malty; } }
    public override string Name { get { return "Malty"; } }
    public override string DisplayName { get { return "Malt"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Malty()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class TutorialGirl : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.TutorialGirl; } }
    public override string Name { get { return "TutorialGirl"; } }
    public override string DisplayName { get { return "Tutorial Chan"; } }
    public override string DescriptionRankOne { get { return "<b>On Buy</b>: Give 5 Health to <sprite name=\"ArrowLeft\"> and <sprite name=\"ArrowRight\">"; } }
    public override string promoteWithName { get { return "None"; } }
    public override int Rank { get { return 1; } }
    public override CardType promoteToName { get { return CardType.None; } }
    public TutorialGirl()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }

    public override Effect[] onBuy()
    {

        Effect[] effects = new Effect[2];
        effects[0] = new Effect
        {
            direction = new Vector2Int(0, 1),
            healthBuff = new StatModifier(5, StatModType.Flat)
        };
        effects[1] = new Effect
        {
            direction = new Vector2Int(0, -1),
            healthBuff = new StatModifier(5, StatModType.Flat)
        };
        return effects;
    }
}

public class Asuna : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Asuna; } }
    public override string Name { get { return "Asuna"; } }
    public override string DisplayName { get { return "Frog Girl"; } }
    public override string DescriptionRankOne { get { return "<b>On Death</b>: Spawn a 3/3 Just Frog"; } }
    public override int Rank { get { return 1; } }
    public Asuna()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }

    public override Effect[] onDeath()
    {

        return null;
    }
}

public class ShokoNishimiya : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.ShokoNishimiya; } }
    public override string Name { get { return "ShokoNishimiya"; } }
    public override string DisplayName { get { return "Basket"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public ShokoNishimiya()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class CC : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.CC; } }
    public override string Name { get { return "CC"; } }
    public override string DisplayName { get { return "Vampy"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public CC()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Megumin : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Megumin; } }
    public override string Name { get { return "Megumin"; } }
    public override string DisplayName { get { return "Subaru"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Megumin()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Aqua : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Aqua; } }
    public override string Name { get { return "Aqua"; } }
    public override string DisplayName { get { return "Wizard"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Aqua()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Holo : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Holo; } }
    public override string Name { get { return "Holo"; } }
    public override string DisplayName { get { return "Camo Maid"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Holo()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Ochaco : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Ochaco; } }
    public override string Name { get { return "Ochaco"; } }
    public override string DisplayName { get { return "Five - Two"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Ochaco()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Raphtalia : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Raphtalia; } }
    public override string Name { get { return "Raphtalia"; } }
    public override string DisplayName { get { return "Pop Star"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Raphtalia()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Mai : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Mai; } }
    public override string Name { get { return "Mai"; } }
    public override string DisplayName { get { return "Staples"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Mai()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class YukinoYukinos : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.YukinoYukinos; } }
    public override string Name { get { return "YukinoYukinos"; } }
    public override string DisplayName { get { return "Wrath"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public YukinoYukinos()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Roxy : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Roxy; } }
    public override string Name { get { return "Roxy"; } }
    public override string DisplayName { get { return "Frog Girl"; } }
    public override string DescriptionRankOne { get { return "<b>On Death</b>: Spawn a 3/3 Just Frog"; } }
    public override int Rank { get { return 1; } }
    public Roxy()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }

    public override Effect[] onDeath()
    {

        return null;
    }
}

public class Ichigo : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Ichigo; } }
    public override string Name { get { return "Ichigo"; } }
    public override string DisplayName { get { return "Ogichi"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override string promoteWithName { get { return "None"; } }
    public override int Rank { get { return 2; } }
    public override CardType promoteToName { get { return CardType.Strelitzia; } }

    public Ichigo()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(10);
        this.Health = new CharacterStat(10);
        this.combatDamage = new CharacterStat(10);
        this.combatHealth = new CharacterStat(10);
    }
}

public class Astolfo : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Astolfo; } }
    public override string Name { get { return "Astolfo"; } }
    public override string DisplayName { get { return "Basket"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Astolfo()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class YunoGasai : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.YunoGasai; } }
    public override string Name { get { return "YunoGasai"; } }
    public override string DisplayName { get { return "Vampy"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public YunoGasai()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class KurumiTokisaki : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.KurumiTokisaki; } }
    public override string Name { get { return "KurumiTokisaki"; } }
    public override string DisplayName { get { return "Subaru"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public KurumiTokisaki()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Bocchi : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Bocchi; } }
    public override string Name { get { return "Bocchi"; } }
    public override string DisplayName { get { return "Wizard"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Bocchi()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Momo : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Momo; } }
    public override string Name { get { return "Momo"; } }
    public override string DisplayName { get { return "Camo Maid"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Momo()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class HistoriaReiss : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.HistoriaReiss; } }
    public override string Name { get { return "HistoriaReiss"; } }
    public override string DisplayName { get { return "Five - Two"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public HistoriaReiss()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Ryo : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Ryo; } }
    public override string Name { get { return "Ryo"; } }
    public override string DisplayName { get { return "Pop Star"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Ryo()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Emilia : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Emilia; } }
    public override string Name { get { return "Emilia"; } }
    public override string DisplayName { get { return "Staples"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Emilia()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Lucy : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Lucy; } }
    public override string Name { get { return "Lucy"; } }
    public override string DisplayName { get { return "Malt"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Lucy()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class AkenoHimejima : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.AkenoHimejima; } }
    public override string Name { get { return "AkenoHimejima"; } }
    public override string DisplayName { get { return "Tutorial Chan"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override string promoteWithName { get { return "None"; } }
    public override int Rank { get { return 1; } }
    public AkenoHimejima()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class TaigaAisaka : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.TaigaAisaka; } }
    public override string Name { get { return "TaigaAisaka"; } }
    public override string DisplayName { get { return "Frog Girl"; } }
    public override string DescriptionRankOne { get { return "<b>On Death</b>: Spawn a 3/3 Just Frog"; } }
    public override int Rank { get { return 1; } }
    public TaigaAisaka()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }

    public override Effect[] onDeath()
    {

        return null;
    }
}

public class Satsuki : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Satsuki; } }
    public override string Name { get { return "Satsuki"; } }
    public override string DisplayName { get { return "Basket"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Satsuki()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Shinobu : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Shinobu; } }
    public override string Name { get { return "Shinobu"; } }
    public override string DisplayName { get { return "Vampy"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Shinobu()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Toga : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Toga; } }
    public override string Name { get { return "Toga"; } }
    public override string DisplayName { get { return "Subaru"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Toga()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Esdeath : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Esdeath; } }
    public override string Name { get { return "Esdeath"; } }
    public override string DisplayName { get { return "Wizard"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Esdeath()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Darkness : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Darkness; } }
    public override string Name { get { return "Darkness"; } }
    public override string DisplayName { get { return "Camo Maid"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Darkness()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class NicoRobin : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.NicoRobin; } }
    public override string Name { get { return "NicoRobin"; } }
    public override string DisplayName { get { return "Five - Two"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public NicoRobin()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Chika : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Chika; } }
    public override string Name { get { return "Chika"; } }
    public override string DisplayName { get { return "Pop Star"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Chika()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Tohru : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Tohru; } }
    public override string Name { get { return "Tohru"; } }
    public override string DisplayName { get { return "Staples"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Tohru()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Rin : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Rin; } }
    public override string Name { get { return "Rin"; } }
    public override string DisplayName { get { return "Wrath"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Rin()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Artoria : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Artoria; } }
    public override string Name { get { return "Artoria"; } }
    public override string DisplayName { get { return "Frog Girl"; } }
    public override string DescriptionRankOne { get { return "<b>On Death</b>: Spawn a 3/3 Just Frog"; } }
    public override int Rank { get { return 1; } }
    public Artoria()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }

    public override Effect[] onDeath()
    {

        return null;
    }
}

public class YokoLittner : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.YokoLittner; } }
    public override string Name { get { return "YokoLittner"; } }
    public override string DisplayName { get { return "Basket"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public YokoLittner()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Kurisu : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Kurisu; } }
    public override string Name { get { return "Kurisu"; } }
    public override string DisplayName { get { return "Vampy"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Kurisu()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Albedo : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Albedo; } }
    public override string Name { get { return "Albedo"; } }
    public override string DisplayName { get { return "Subaru"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Albedo()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Rebecca : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Rebecca; } }
    public override string Name { get { return "Rebecca"; } }
    public override string DisplayName { get { return "Wizard"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Rebecca()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Kaguya : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Kaguya; } }
    public override string Name { get { return "Kaguya"; } }
    public override string DisplayName { get { return "Camo Maid"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Kaguya()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Miku : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Miku; } }
    public override string Name { get { return "Miku"; } }
    public override string DisplayName { get { return "Five - Two"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Miku()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Mikasa : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Mikasa; } }
    public override string Name { get { return "Mikasa"; } }
    public override string DisplayName { get { return "Pop Star"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Mikasa()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Nami : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Nami; } }
    public override string Name { get { return "Nami"; } }
    public override string DisplayName { get { return "Staples"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Nami()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Asuka : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Asuka; } }
    public override string Name { get { return "Asuka"; } }
    public override string DisplayName { get { return "Malt"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Asuka()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Ram : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Ram; } }
    public override string Name { get { return "Ram"; } }
    public override string DisplayName { get { return "Malt"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Ram()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class SailorMoon : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.SailorMoon; } }
    public override string Name { get { return "SailorMoon"; } }
    public override string DisplayName { get { return "Tutorial Chan"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override string promoteWithName { get { return "None"; } }
    public override int Rank { get { return 1; } }
    public override CardType promoteToName { get { return CardType.None; } }
    public SailorMoon()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Kanna : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Kanna; } }
    public override string Name { get { return "Kanna"; } }
    public override string DisplayName { get { return "Frog Girl"; } }
    public override string DescriptionRankOne { get { return "<b>On Death</b>: Spawn a 3/3 Just Frog"; } }
    public override int Rank { get { return 1; } }
    public Kanna()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }

    public override Effect[] onDeath()
    {

        return null;
    }
}

public class RyukoMatoi : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.RyukoMatoi; } }
    public override string Name { get { return "RyukoMatoi"; } }
    public override string DisplayName { get { return "Basket"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public RyukoMatoi()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Rem : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Rem; } }
    public override string Name { get { return "Rem"; } }
    public override string DisplayName { get { return "Vampy"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Rem()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Rias : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Rias; } }
    public override string Name { get { return "Rias"; } }
    public override string DisplayName { get { return "Subaru"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Rias()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Hinata : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Hinata; } }
    public override string Name { get { return "Hinata"; } }
    public override string DisplayName { get { return "Wizard"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Hinata()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Rei : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Rei; } }
    public override string Name { get { return "Rei"; } }
    public override string DisplayName { get { return "Camo Maid"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public Rei()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class NobaraKugisaki : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.NobaraKugisaki; } }
    public override string Name { get { return "NobaraKugisaki"; } }
    public override string DisplayName { get { return "Five - Two"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override int Rank { get { return 1; } }
    public NobaraKugisaki()
    {
        canGainXP = true;
        this.Damage = new CharacterStat(1);
        this.Health = new CharacterStat(1);
        this.combatDamage = new CharacterStat(1);
        this.combatHealth = new CharacterStat(1);
    }
}

public class Strelitzia : Card
{
    public override bool IsImplimented { get { return true; } }
    public override CardType type { get { return CardType.Strelitzia; } }
    public override string Name { get { return "Strelitzia"; } }
    public override string DisplayName { get { return "Sterlizzi"; } }
    public override string DescriptionRankOne { get { return ""; } }
    public override string promoteWithName { get { return "None"; } }
    public override int Rank { get { return 0; } }
    public override CardType promoteToName { get { return CardType.None; } }

    public Strelitzia()
    {
        this.Damage = new CharacterStat(25);
        this.Health = new CharacterStat(25);
        this.combatDamage = new CharacterStat(25);
        this.combatHealth = new CharacterStat(25);
    }
}
