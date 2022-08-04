using FishNet.Serializing;
using Game.Scripts.Runtime.Gameplay.Units.Player.Characters.Data;

namespace Game.Scripts.Runtime.Core.Network.Serializers
{
    public static class CharacterStatsSerializer
    {
        public static void WriteCharacterStats(this Writer writer, CharacterStats value)
        {
            writer.WriteUInt16(value.Hp);
            writer.WriteUInt16(value.Def);
            writer.WriteUInt16(value.Stamina);

            writer.WriteSingle(value.HpRegen);
            writer.WriteSingle(value.DefRegen);
            writer.WriteSingle(value.StaminaRegen);

            writer.WriteSingle(value.CooldownBetweenDash);
        }

        public static CharacterStats ReadCharacterStats(this Reader reader)
        {
            var stats =
                new CharacterStats(
                    reader.ReadUInt16(), reader.ReadUInt16(), reader.ReadUInt16(), 
                    reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), 
                    reader.ReadSingle());

            return stats;
        }
    }
}