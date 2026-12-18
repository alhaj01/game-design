using UnityEngine;

// The player's saved progress: coins, which cars are owned, which car each player drives.
// It lives in PlayerPrefs, so it stays when you close the game.
public static class PlayerData
{
    const string CoinsKey = "coins", OwnedKey = "owned", Car1Key = "car1", Car2Key = "car2";

    public static int Coins { get { return PlayerPrefs.GetInt(CoinsKey, 0); } }

    public static void AddCoins(int amount)
    {
        PlayerPrefs.SetInt(CoinsKey, Coins + amount);
        PlayerPrefs.Save();
    }

    public static bool SpendCoins(int amount)
    {
        if (Coins < amount) return false;
        PlayerPrefs.SetInt(CoinsKey, Coins - amount);
        PlayerPrefs.Save();
        return true;
    }

    // car 0 is the starter car and is always owned
    public static bool Owns(int carId)
    {
        if (carId == 0) return true;
        foreach (string part in PlayerPrefs.GetString(OwnedKey, "").Split(','))
            if (part == carId.ToString()) return true;
        return false;
    }

    public static void Unlock(int carId)
    {
        if (Owns(carId)) return;
        string s = PlayerPrefs.GetString(OwnedKey, "");
        PlayerPrefs.SetString(OwnedKey, s == "" ? carId.ToString() : s + "," + carId);
        PlayerPrefs.Save();
    }

    public static int SelectedCar(int player) { return PlayerPrefs.GetInt(player == 2 ? Car2Key : Car1Key, 0); }

    public static void SelectCar(int player, int carId)
    {
        PlayerPrefs.SetInt(player == 2 ? Car2Key : Car1Key, carId);
        PlayerPrefs.Save();
    }

    public static void ResetAll()
    {
        PlayerPrefs.DeleteKey(CoinsKey); PlayerPrefs.DeleteKey(OwnedKey);
        PlayerPrefs.DeleteKey(Car1Key); PlayerPrefs.DeleteKey(Car2Key);
        PlayerPrefs.Save();
    }
}
