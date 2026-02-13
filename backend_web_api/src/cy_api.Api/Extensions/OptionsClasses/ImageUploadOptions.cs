namespace cy_api.Api.Extensions.OptionsClasses;

/// <summary>
/// Defines restrictions for Image uploading
/// 
/// </summary>
public static class ImageUploadOptions
{
    /// <value>Maximum size of for a single file.</value>
    public const long MaxFileSizeBytes = 5 * 1024 * 1024;

    /// <value>Allowed file types.</value>
    public static readonly string[] AllowedContentTypes =
    {
        "image/jpeg",
        "image/png"
    };

    public static readonly string OptionMain = "Main";
    public static readonly string OptionOther = "Other";
    
    /// <value>Allowed image types. Each game can have one main image and multiple other images.</value>
    public static readonly string[] AllowedImageGroups =
    {
        OptionMain, OptionOther
    };
}