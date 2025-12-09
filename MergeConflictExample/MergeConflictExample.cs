using System;
using System.Collections.Generic;
using Jypeli;
using Jypeli.Assets;
using Jypeli.Controls;
using Jypeli.Widgets;

namespace MergeConflictExample;

/// @author karel
/// @version 09.12.2025
/// <summary>
/// 
/// </summary>
public class MergeConflictExample : PhysicsGame
{
    public override void Begin()
    {
        PhysicsObject nelio = new PhysicsObject(100, 100, Shape.Rectangle);
        Add(nelio);

        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
    }
}