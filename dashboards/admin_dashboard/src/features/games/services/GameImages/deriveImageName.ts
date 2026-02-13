function deriveImageNameFromUrl(url: string): string {
  try {
    const parts = url.split("/");
    return parts[parts.length - 1];
  } catch {
    return "unknown_image_name";
  }
}

export default deriveImageNameFromUrl;
