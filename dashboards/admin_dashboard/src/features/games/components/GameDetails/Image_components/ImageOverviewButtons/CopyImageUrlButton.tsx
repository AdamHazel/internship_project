import { Button } from "@/components/ui/button";

import { showInfoToast } from "@/services/toaster/toaster_functions";
import { showErrorToast } from "@/services/toaster/toaster_functions";

type CopyImageUrlButtonProps = {
  imageUrl: string;
};

export default function CopyImageUrlButton({
  imageUrl,
}: CopyImageUrlButtonProps) {
  const handleCopyImageUrl = async () => {
    try {
      await navigator.clipboard.writeText(imageUrl);
      showInfoToast("Image URL copied to clipboard!");
    } catch (err) {
      showErrorToast("Failed to copy image URL. " + (err as Error).message);
    }
  };

  return (
    <Button
      className="cursor-pointer outline-none"
      onClick={handleCopyImageUrl}
    >
      Copy URL
    </Button>
  );
}
