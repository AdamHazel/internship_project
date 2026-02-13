import { useEffect, useState } from "react";
import { useAuth0 } from "@auth0/auth0-react";

import Uppy from "@uppy/core";
import XHRUpload from "@uppy/xhr-upload";
import { config } from "@/config/config";

import { Button } from "@/components/ui/button";
import GameImageDashboard from "./GameImageDashboard";
import { showSuccessToast } from "@/services/toaster/toaster_functions";
import { showErrorToast } from "@/services/toaster/toaster_functions";

import { useUploadGameImage } from "@/features/games/hooks/useUploadGameImage";

import type {
  ArcadeGameInformation,
  ImageCategory,
} from "@/features/games/types";

type GameImageUploaderProps = {
  game: ArcadeGameInformation;
  mode: ImageCategory;
  onClose: () => void;
};

export default function GameImageUploader({
  game,
  mode,
  onClose,
}: GameImageUploaderProps) {
  const { getAccessTokenSilently } = useAuth0();
  const BASE_API_URL = config.apiBaseUrl;
  const { mutate, isPending } = useUploadGameImage();

  const [uppy] = useState(() =>
    new Uppy({
      autoProceed: false,
      restrictions: {
        maxNumberOfFiles: mode === "Main" ? 1 : 10,
        allowedFileTypes: [".jpg", ".jpeg", ".png", "image/jpeg", "image/png"],
        maxFileSize: 5 * 1024 * 1024, // 5 MB
      },
    }).use(XHRUpload, {
      endpoint: `${BASE_API_URL}/games/${game.id}/images?imageType=${mode}`,
      method: "POST",
      formData: true,
      fieldName: "file",
      onBeforeRequest: async (xhr) => {
        const token = await getAccessTokenSilently();
        xhr.setRequestHeader("Authorization", `Bearer ${token}`);
      },
      limit: 1,
      getResponseData: (xhr) => {
        if (!xhr.response) return {};

        try {
          return JSON.parse(xhr.response);
        } catch {
          return {};
        }
      },
    })
  );

  useEffect(() => {
    return () => {
      uppy.destroy();
    };
  }, [uppy]);

  async function handleStartUpload() {
    if (uppy.getFiles().length === 0) {
      showErrorToast("Please select at least one image to upload.");
      return;
    }
    mutate(
      { uppy },
      {
        onSuccess: () => {
          showSuccessToast("Images uploaded successfully.");
          onClose();
        },
        onError: (error: Error) => {
          showErrorToast(`${error.message || ""}`.trim());
        },
      }
    );
  }
  return (
    <div className="rounded-sm border p-4">
      <div className="flex items-center justify-between">
        {mode === "Main" ? (
          game.images.main !== null && game.images.main.length > 0 ? (
            <div>
              <h2 className="text-lg font-medium">Replace Main Image</h2>
              <p className="text-sm font-small">
                Current main image will be replaced.
              </p>
            </div>
          ) : (
            <h2 className="text-lg font-medium">Upload Main Image</h2>
          )
        ) : (
          <h2 className="text-lg font-medium">Upload Other Images</h2>
        )}
        <Button variant="ghost" size="sm" onClick={onClose}>
          Close Uploader
        </Button>
      </div>
      <div className="mt-4">
        <GameImageDashboard uppy={uppy} />
        <Button
          className="mt-2 cursor-pointer"
          onClick={handleStartUpload}
          disabled={isPending}
        >
          {isPending ? "Uploading..." : "Start Upload"}
        </Button>
      </div>
    </div>
  );
}
