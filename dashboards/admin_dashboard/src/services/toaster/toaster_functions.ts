import { toast } from "sonner";

export function showErrorToast(message: string, statusCode?: number) {
  toast.dismiss();
  if (statusCode == 403) {
    toast.error("You do not have permission to perform this action.");
    return;
  }
  if (statusCode) message = ` Status code ${statusCode}: ${message}`;
  toast.error(message);
}

export function showSuccessToast(message: string) {
  toast.dismiss();
  toast.success(message);
}

export function showInfoToast(message: string) {
  toast.dismiss();
  toast(message);
}
