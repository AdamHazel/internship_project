import { Button } from "@/components/ui/button";

import useDeleteCompanyAdmin from "../../hooks/useDeleteCompanyAdmin";
import { showSuccessToast } from "@/services/toaster/toaster_functions";
import { showErrorToast } from "@/services/toaster/toaster_functions";

import type { AxiosError } from "axios";

type DeleteConnectedAdminButtonProps = {
  companyId: string;
  userId: string;
};

export default function DeleteConnectedAdminButton({
  companyId,
  userId,
}: DeleteConnectedAdminButtonProps) {
  const { mutate, isPending } = useDeleteCompanyAdmin();

  async function handleRemoveAdmin(event: React.FormEvent<HTMLButtonElement>) {
    event.preventDefault();
    console.log("Company ID:", companyId, "User ID:", userId);

    mutate(
      { companyId, userId },
      {
        onSuccess: () => {
          showSuccessToast("Admin removed successfully.");
        },
        onError: (err: unknown) => {
          const axiosError = err as AxiosError;
          showErrorToast(
            `${axiosError.response?.data}`,
            axiosError.response?.status
          );
        },
      }
    );
  }

  return (
    <Button
      className="cursor-pointer hover:bg-[#691506]"
      onClick={handleRemoveAdmin}
      disabled={isPending}
    >
      {isPending ? "Removing..." : "Remove Admin"}
    </Button>
  );
}
