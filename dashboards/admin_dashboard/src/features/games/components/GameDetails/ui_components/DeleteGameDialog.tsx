import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";

import useDeleteGame from "@/features/games/hooks/useDeleteGame";

import { showSuccessToast } from "@/services/toaster/toaster_functions";
import { showErrorToast } from "@/services/toaster/toaster_functions";

import type { ArcadeGameInformation } from "@/features/games/types";
import type { AxiosError } from "axios";

type DeleteGameDialogProps = {
  game: ArcadeGameInformation | null;
  open: boolean;
  onOpenChange: (open: boolean) => void;
};

export default function DeleteGameDialog({
  game,
  open,
  onOpenChange,
}: DeleteGameDialogProps) {
  const { mutate, isPending } = useDeleteGame();
  if (!game) return null;

  async function handleDelete(event: React.FormEvent<HTMLButtonElement>) {
    if (!game) return;
    event.preventDefault();

    mutate(game.id, {
      onSuccess: () => {
        showSuccessToast("Game deleted successfully.");
        onOpenChange(false);
      },
      onError: (err: unknown) => {
        const axiosError = err as AxiosError;
        showErrorToast(
          `${axiosError.response?.data}`,
          axiosError.response?.status
        );
      },
    });
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent
        className="sm:max-w-md md:max-w-md lg:max-w-xl xl:max-w-xl 2xl:max-w-xl"
        onInteractOutside={(event) => event.preventDefault()}
      >
        <DialogHeader>
          <DialogTitle>Delete game : {game.name}</DialogTitle>
        </DialogHeader>
        <div>
          Are you sure you want to delete this game?
          <p className="text-stone-700 italic text-xs md:text-base mt-2">
            This action cannot be undone.
          </p>
        </div>
        <div className="flex flex-col md:flex-row gap-3 md:justify-end">
          <Button
            className="hover:bg-[#691506]"
            disabled={isPending}
            onClick={handleDelete}
          >
            {isPending ? "Deleting..." : "Delete"}
          </Button>
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            Cancel
          </Button>
        </div>
      </DialogContent>
    </Dialog>
  );
}
