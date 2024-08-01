using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buymanager : MonoBehaviour
{
    public int gold;
    public int health = 10;
    public int round = 0;
    public int currentRank = 1;
    [SerializeField]
    private BuySlot[] shopSlots = new BuySlot[5];
    private Team alliedTeam;
    [SerializeField]
    private CardSlot bonusSlotOne;
    [SerializeField]
    private CardSlot bonusSlotTwo;
    public CardSlot[] fieldSlots = new CardSlot[12];
    public TMP_Text textGold;
    public TMP_Text textHealth;
    public TMP_Text textRound;
    [SerializeField]
    private Animator canvasAnim;
    private Field field = new Field();

    void newRound()
    {
        if (CardData.currentTeam == null)
        {
            round = 1;
        }else{
            round = CardData.currentTeam.round + 1;
        }
        
        gold += 11;
        setField();
        respawnAll();
    }

    private void setField()
    {
        if (CardData.currentTeam != null)
        {
            alliedTeam = CardData.currentTeam;
            int i = 6;
            foreach (var card in alliedTeam.totalCards)
            {
                if (fieldSlots[i] != null)
                {
                    fieldSlots[i].spawnCard(card);
                }
                i++;
            }
        }
        field.SetSlots(fieldSlots);
    }

    public void BuyTrigger(Card card)
    {
        Effect[] effects = card.onSell();
        field.ParseOnBuyEffects(card, 1);
    }

    public void LevelUpTrigger()
    {

    }

    private void setData()
    {
        Card[] cards = new Card[6];
        int j = 0;
        for(int i = 6; i < fieldSlots.Length; i++)
        {
            cards[j] = fieldSlots[i].cardInSlot;
            j++;
        }
        
        alliedTeam = new Team(round, cards);
        CardData.currentTeam = alliedTeam;
    }

    public void Bonus()
    {
        if(!canvasAnim.GetBool("BonusOut"))
        {
            canvasAnim.SetTrigger("OpenBonus");
            canvasAnim.SetBool("BonusOut", true);
            SpawnBonusCard();
        }else
        {
            SpawnBonusCard();
        }
    }

    private void SpawnBonusCard()
    {
        if(bonusSlotOne.cardInSlot == null)
        {
            bonusSlotOne.spawnTierCard(this.currentRank + 1);
        }else if(bonusSlotTwo.cardInSlot == null)
        {
            bonusSlotTwo.spawnTierCard(this.currentRank + 1);
        }else if(bonusSlotOne.cardInSlot != null && bonusSlotTwo.cardInSlot != null)
        {
            foreach (var slot in shopSlots)
            {
                if (slot.cardInSlot == null)
                {
                    slot.spawnTierCard(this.currentRank + 1);
                    return;
                }
            }
            bonusSlotOne.spawnTierCard(this.currentRank + 1);
        }
    }

    public void enterCombat()
    {
        setData();
        this.GetComponent<API>().PostCurrentTeam();
        SceneManager.LoadScene("BattleMenu");
    }

    // Start is called before the first frame update
    void Start()
    {
        newRound();
    }

    // Update is called once per frame
    void Update()
    {
        textGold.text = "Gold: " + gold.ToString();
        textHealth.text = "Health: " + health.ToString() + "/10";
        textRound.text = "Round: " + round.ToString();
        this.GetComponent<API>().GetNewEnemyTeam(round);
    }


    public void respawnAll()
    {
        if (!bonusSlotOne.GetComponent<BuySlot>().isFrozen){
            bonusSlotOne.despawnCard();
        }
        if (!bonusSlotTwo.GetComponent<BuySlot>().isFrozen){
            bonusSlotTwo.despawnCard();
        }
        bonusSlotOne.isBuyer = false;
        bonusSlotTwo.isBuyer = false;
        if (gold >= 1){
            gold -= 1;
            foreach (var slot in shopSlots)
            {
                slot.spawnTierCard(Random.Range(1, this.currentRank + 1));
            }
        }
    }

    public void buy(Card card)
    {
        gold -= card.price;
        
    }
}
