import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";

import EditCompanyForm from "../EditCompanies/EditCompanyForm";
import type { CompanyInformationWithLocations } from "../../types";

type EditCompanyDialogProps = {
  open: boolean;
  info: CompanyInformationWithLocations | null;
  onOpenChange: (open: boolean) => void;
};

export default function EditCompanyDialog({
  open,
  onOpenChange,
  info,
}: EditCompanyDialogProps) {
  if (!info) return null;

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent
        className="sm:max-w-md md:max-w-xl lg:max-w-4xl xl:max-w-6xl 2xl:max-w-7xl max-h-[80vh] overflow-y-auto"
        onInteractOutside={(event) => event.preventDefault()}
      >
        <DialogHeader>
          <DialogTitle>{info.name}</DialogTitle>
        </DialogHeader>
        <EditCompanyForm companyInfo={info} onOpenChange={onOpenChange} />
      </DialogContent>
    </Dialog>
  );
}
