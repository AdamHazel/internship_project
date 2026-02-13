import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import useDeletePricePlan from "../../hooks/useDeletePricePlan";
import { showSuccessToast } from "@/services/toaster/toaster_functions";
import { showErrorToast } from "@/services/toaster/toaster_functions";
import type { SimplePricePlanInformation } from "../../types";
import type { AxiosError } from "axios";

type DeletePricePlanDialogProps = {
  plan: SimplePricePlanInformation | null;
  open: boolean;
  onOpenChange: (open: boolean) => void;
};

export default function DeletePricePlanDialog({
  plan,
  open,
  onOpenChange,
}: DeletePricePlanDialogProps) {
  const { mutate, isPending } = useDeletePricePlan();

  if (!plan) return null;

  async function handleDelete(event: React.FormEvent<HTMLButtonElement>) {
    if (!plan) return;

    event.preventDefault();
    mutate(plan.id, {
      onSuccess: () => {
        showSuccessToast("Price plan deleted successfully.");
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
          <DialogTitle>Delete price plan : {plan.pricePlanName}</DialogTitle>
        </DialogHeader>
        <div>
          Are you sure you want to delete this price plan?
          <p className="text-stone-700 italic text-xs md:text-base mt-2">
            This action cannot be undone. If a game is currently using this
            price plan, it will be set to the default plan.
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
