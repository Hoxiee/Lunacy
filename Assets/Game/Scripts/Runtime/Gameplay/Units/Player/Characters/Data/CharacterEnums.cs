using System;

namespace Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data
{
    public enum DashType : byte
    {
        None,
        Default,
        Fantom,
    }

    public enum ObtainingType : byte
    {
        None,
        FreeForStart,
        Recruitment,
        Salvation,
        Summon,
    }
    
    [Flags]
    public enum TrailCondition : uint
    {
        None = 0,
        Walking = 1,
        Dashing = 1 << 1,
        Attacking = 1 << 2,
    }
    
    [Flags]
    public enum StateMask : uint
    {
        StandingOnly = 0,
        Standing = 1,
        Walking = 1 << 1,
        Dashing = 1 << 2,
        Death = 1 << 3,
        Interaction = 1 << 4,
    }
}