using UnityEngine;

public class CharacterShopManager : MonoBehaviour
{
    [System.Serializable]
    public class Character
    {
        public int id;
        public int price;
    }

    public Character[] characters;

    public void BuyCharacter(int id)
    {
        string key = "char_" + id;

        if (PlayerPrefs.GetInt(key, 0) == 1)
        {
            SelectCharacter(id);
            return;
        }

        Character ch = GetCharacter(id);

        if (GameManager.Instance.SpendMoney(ch.price))
        {
            PlayerPrefs.SetInt(key, 1);
            SelectCharacter(id);
        }
    }

    void SelectCharacter(int id)
    {
        PlayerPrefs.SetInt("SelectedCharacter", id);
        PlayerPrefs.Save();
    }

    Character GetCharacter(int id)
    {
        foreach (Character c in characters)
            if (c.id == id)
                return c;

        return null;
    }
}
