using System;
using System.Collections.Generic;
using Task4_Command.Application;

namespace Task4_Command.Infrastructure
{
    public class RemoteControl
    {
        private ICommand[] _onCommands;
        private ICommand[] _offCommands;
        private Stack<ICommand> _undoStack = new Stack<ICommand>();
        private NoCommand _noCmd = new NoCommand();

        public RemoteControl(int slots)
        {
            _onCommands  = new ICommand[slots];
            _offCommands = new ICommand[slots];
            for (int i = 0; i < slots; i++) { _onCommands[i] = _noCmd; _offCommands[i] = _noCmd; }
        }

        public void SetCommand(int slot, ICommand on, ICommand off)
        {
            _onCommands[slot]  = on;
            _offCommands[slot] = off;
        }

        public void OnButton(int slot)
        {
            Console.Write($"  [Кнопка ON слот {slot}] → ");
            _onCommands[slot].Execute();
            _undoStack.Push(_onCommands[slot]);
        }

        public void OffButton(int slot)
        {
            Console.Write($"  [Кнопка OFF слот {slot}] → ");
            _offCommands[slot].Execute();
            _undoStack.Push(_offCommands[slot]);
        }

        public void UndoButton()
        {
            if (_undoStack.Count == 0) { Console.WriteLine("  Нечего отменять"); return; }
            var last = _undoStack.Pop();
            Console.Write("  UNDO → ");
            last.Undo();
        }
    }
}
