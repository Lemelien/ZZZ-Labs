using System.ComponentModel;

namespace Shared
{
    /// <summary>Объект переноса данных агента между слоями приложения.</summary>
    public class AgentDto : INotifyPropertyChanged
    {
        private int _id = 0;
        private string _name = "";
        private string _faction = "";
        private string _attribute = "";
        private string _specialty = "";
        private string _rank = "A";
        private string _imageFile = "";

        /// <summary>Уведомляет подписчиков об изменении свойства DTO.</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Идентификатор агента.</summary>
        public int Id
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        /// <summary>Имя агента.</summary>
        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        /// <summary>Фракция агента.</summary>
        public string Faction
        {
            get { return _faction; }
            set
            {
                _faction = value;
                OnPropertyChanged(nameof(Faction));
            }
        }

        /// <summary>Атрибут агента.</summary>
        public string Attribute
        {
            get { return _attribute; }
            set
            {
                _attribute = value;
                OnPropertyChanged(nameof(Attribute));
            }
        }

        /// <summary>Специализация агента.</summary>
        public string Specialty
        {
            get { return _specialty; }
            set
            {
                _specialty = value;
                OnPropertyChanged(nameof(Specialty));
            }
        }

        /// <summary>Ранг агента.</summary>
        public string Rank
        {
            get { return _rank; }
            set
            {
                _rank = value;
                OnPropertyChanged(nameof(Rank));
            }
        }

        /// <summary>Имя файла или путь к изображению.</summary>
        public string ImageFile
        {
            get { return _imageFile; }
            set
            {
                _imageFile = value;
                OnPropertyChanged(nameof(ImageFile));
                OnPropertyChanged(nameof(ImagePath));
            }
        }

        /// <summary>Возвращает путь к существующему изображению.</summary>
        public string? ImagePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ImageFile))
                    return null;
                string path = ImageFile;
                if (!Path.IsPathRooted(path))
                    path = Path.Combine(AppContext.BaseDirectory, "Assets", path);
                if (File.Exists(path))
                    return path;
                return null;
            }
        }

        /// <summary>Вызывает событие изменения свойства.</summary>
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
