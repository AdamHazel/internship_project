import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import type { SimplePricePlanInformation } from "../../types";
import EditPricePlanForm from "./EditPricePlanForm";

type EditPricePlanButtonProps = {
  plan: SimplePricePlanInformation | null;
  open: boolean;
  onOpenChange: (open: boolean) => void;
};

export default function EditPricePlanDialog({
  plan,
  open,
  onOpenChange,
}: EditPricePlanButtonProps) {
  if (!plan) return null;

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent
        className="sm:max-w-md md:max-w-xl lg:max-w-4xl xl:max-w-6xl 2xl:max-w-7xl"
        onInteractOutside={(event) => event.preventDefault()}
      >
        <DialogHeader>
          <DialogTitle>Edit price plan</DialogTitle>
        </DialogHeader>

        <EditPricePlanForm
          plan={plan}
          closeDialog={() => onOpenChange(false)}
        />
      </DialogContent>
    </Dialog>
  );
}
