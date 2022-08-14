using System;

namespace Lunacy.Runtime.Gameplay.Entities.Units.Character.Data
{
    public enum DashType : byte
    {
        None,
        Dash,
        Blink,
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
}