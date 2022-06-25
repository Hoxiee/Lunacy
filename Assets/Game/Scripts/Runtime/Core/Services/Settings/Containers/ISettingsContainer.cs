namespace Lunacy.Core.Services.Settings.Containers
{
    public interface ISettingsContainer
    {
        public void Load();
        public void Save();
    }
}