import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";

import useDeleteCompany from "../../hooks/useDeleteCompany";

import { showSuccessToast } from "@/services/toaster/toaster_functions";
import { showErrorToast } from "@/services/toaster/toaster_functions";

import type { CompanyInformationWithLocations } from "../../types";
import type { AxiosError } from "axios";

type DeleteCompanyDialogProps = {
  company: CompanyInformationWithLocations | null;
  open: boolean;
  onOpenChange: (open: boolean) => void;
};

export default function DeleteCompanyDialog({
  company,
  open,
  onOpenChange,
}: DeleteCompanyDialogProps) {
  const { mutate, isPending } = useDeleteCompany();
  if (!company) return null;

  async function handleDelete(event: React.FormEvent<HTMLButtonElement>) {
    if (!company) return;
    event.preventDefault();

    mutate(company.id, {
      onSuccess: () => {
        showSuccessToast("Company deleted successfully.");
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
          <DialogTitle>Delete company : {company.name}</DialogTitle>
        </DialogHeader>
        <div>
          Are you sure you want to delete this company?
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
