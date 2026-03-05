using Task4_Command.Application;
using Task4_Command.Domain;

namespace Task4_Command.Infrastructure
{
    public class StereoOnWithCDCommand : ICommand
    {
        Stereo _stereo;
        public StereoOnWithCDCommand(Stereo s) { _stereo = s; }
        public void Execute() { _stereo.On(); _stereo.SetCd(); _stereo.SetVolume(11); }
        public void Undo()    => _stereo.Off();
    }
}
