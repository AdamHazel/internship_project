import { useMutation, useQueryClient } from "@tanstack/react-query";

import type Uppy from "@uppy/core";

type UploadGameImagesParams = {
  uppy: Uppy;
};

export function useUploadGameImage() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ uppy }: UploadGameImagesParams) => {
      const files = uppy.getFiles();
      if (files.length === 0) {
        throw new Error("No files selected");
      }
      const result = await uppy.upload();
      if (result?.failed && result.failed.length > 0) {
        throw new Error("Some files failed to upload.");
      }
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["games"] });
    },
  });
}
