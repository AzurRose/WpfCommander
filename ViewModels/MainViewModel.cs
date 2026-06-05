using WpfCommander.Services;
using WpfCommander.ViewModels;

namespace WpfCommander.Views
{
    // Главная ViewModel, которая хранит обе панели
    public class MainViewModel
    {
        public PanelViewModel LeftPanel { get; }
        public PanelViewModel RightPanel { get; }

        // Активная панель (та, где сейчас фокус)
        public PanelViewModel ActivePanel { get; set; }
        // Пассивная панель (куда будет копирование/перемещение)
        public PanelViewModel PassivePanel { get; set; }

        // Ссылка на сервис — нужна MainWindow для операций
        public FileManagerService Service { get; }

        public MainViewModel(FileManagerService service)
        {
            Service = service;
            LeftPanel = new PanelViewModel(service);
            RightPanel = new PanelViewModel(service);

            // По умолчанию левая панель — активная
            ActivePanel = LeftPanel;
            PassivePanel = RightPanel;
        }
    }
}
