using System;

namespace Task4_Command.Domain
{
    public class Stereo
    {
        public void On()           => Console.WriteLine("  Стерео: включено");
        public void Off()          => Console.WriteLine("  Стерео: выключено");
        public void SetCd()        => Console.WriteLine("  Стерео: режим CD");
        public void SetVolume(int v)=> Console.WriteLine($"  Стерео: громкость = {v}");
    }
}
