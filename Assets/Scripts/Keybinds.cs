using UnityEngine;

public static class Keybinds
{
    [Header("Movement Keys")]
    public static KeyCode left_move = KeyCode.A;
    public static KeyCode right_move = KeyCode.D;
    public static KeyCode up_move = KeyCode.W;
    public static KeyCode down_move = KeyCode.S;

    [Header("Pause Menu")]
    public static KeyCode pauseKey = KeyCode.Escape;
    public static KeyCode menuKey = KeyCode.M;
}
