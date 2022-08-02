using System;
using FishNet.Serializing;

namespace Game.Scripts.Runtime.Core.Network.Serializers
{
    public static class TypeSerializer
    {
        public static void WriteType(this Writer writer, Type value)
        {
            writer.WriteString(value.FullName);
        }
        
        public static Type ReadType(this Reader reader)
        {
            return Type.GetType(reader.ReadString(), true);
        }
    }
}