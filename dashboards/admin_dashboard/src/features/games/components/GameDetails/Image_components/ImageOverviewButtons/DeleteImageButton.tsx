import { Button } from "@/components/ui/button";
import { useState } from "react";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "@/components/ui/dialog";

import useDeleteGameImage from "@/features/games/hooks/useDeleteGameImage";
import { showSuccessToast } from "@/services/toaster/toaster_functions";
import { showErrorToast } from "@/services/toaster/toaster_functions";

import type { AxiosError } from "axios";

type DeleteImageUrlButtonProps = {
  name: string;
  imageUrl: string;
  gameId: string;
};

export default function DeleteImageButton({
  name,
  imageUrl,
  gameId,
}: DeleteImageUrlButtonProps) {
  const [isOpen, setIsOpen] = useState(false);
  const { mutate, isPending } = useDeleteGameImage();

  async function handleDeleteImage(event: React.FormEvent<HTMLButtonElement>) {
    event.preventDefault();
    mutate(
      { gameId, imageUrl },
      {
        onSuccess: () => {
          showSuccessToast("Image deleted successfully.");
          setIsOpen(false);
        },
        onError: (err: unknown) => {
          const axiosError = err as AxiosError;
          showErrorToast(
            `${axiosError.response?.data}`,
            axiosError.response?.status
          );
          setIsOpen(false);
        },
      }
    );
  }

  return (
    <Dialog open={isOpen} onOpenChange={setIsOpen}>
      <DialogTrigger asChild>
        <Button className="cursor-pointer bg-[#A31621] hover:bg-[#DF2C3B] outline-none">
          Delete Image
        </Button>
      </DialogTrigger>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Confirm Deletion of {name}</DialogTitle>
        </DialogHeader>
        Are you sure you want to delete this image?
        <div className="mt-4 flex justify-end gap-2">
          <Button
            className="cursor-pointer bg-[#A31621] hover:bg-[#DF2C3B] outline-none"
            onClick={handleDeleteImage}
          >
            {isPending ? "Deleting..." : "Delete"}
          </Button>
          <Button variant="outline" onClick={() => setIsOpen(false)}>
            Cancel
          </Button>
        </div>
      </DialogContent>
    </Dialog>
  );
}
