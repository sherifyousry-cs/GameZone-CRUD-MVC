namespace GameZone.Setting
{
    public static class FileSetting
    {
        public static string ImageFolderPath { get; set; } = "image/game";
        public const string AllowedExtensions = ".jpg,.jpeg,.png";
        public const int MaxFileSizeInMB = 1;
        public const int MaxFileSizeInBytes = MaxFileSizeInMB * 1024 * 1024;
    }
}

