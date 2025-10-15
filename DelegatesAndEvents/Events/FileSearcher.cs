using DelegatesAndEvents.Events;
using System;
using System.IO;

namespace DelegatesAndEvents.Events
{
    public class FileSearcher
    {
        public event EventHandler<FileArgs>? FileFound;

        public void Search(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException($"Каталог {directoryPath} не найден.");

            foreach (var file in Directory.GetFiles(directoryPath))
            {
                var args = new FileArgs(file);
                OnFileFound(args);

                if (args.Cancel)
                {
                    Console.WriteLine("Поиск был отменён из обработчика.");
                    break;
                }
            }
        }

        protected virtual void OnFileFound(FileArgs e)
        {
            FileFound?.Invoke(this, e);
        }
    }
}
