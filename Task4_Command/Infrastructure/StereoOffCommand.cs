using Task4_Command.Application;
using Task4_Command.Domain;

namespace Task4_Command.Infrastructure
{
    public class StereoOffCommand : ICommand
    {
        Stereo _stereo;
        public StereoOffCommand(Stereo s) { _stereo = s; }
        public void Execute() => _stereo.Off();
        public void Undo()    { _stereo.On(); _stereo.SetCd(); _stereo.SetVolume(11); }
    }
}
