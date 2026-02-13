import { useEffect, useState } from "react";
import { Button } from "@/components/ui/button";
import { ChevronDown, ChevronUp } from "lucide-react";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from "@/components/ui/collapsible";
import { FieldSeparator } from "@/components/ui/field";

import { showErrorToast } from "@/services/toaster/toaster_functions";

import useFetchCompanyAdmins from "../../hooks/useFetchCompanyAdmins";
import AddAdminForm from "../ManageAdmins/AddAdminForm";
import ConnectedAdminsViewer from "../ManageAdmins/ConnectedAdminsViewer";

import type { CompanyInformationWithLocations } from "../../types";
import type { AxiosError } from "axios";

type ManageCompanyAdminsDialogProps = {
  open: boolean;
  info: CompanyInformationWithLocations | null;
  onOpenChange: (open: boolean) => void;
};

export default function ManageCompanyAdminsDialog({
  open,
  onOpenChange,
  info,
}: ManageCompanyAdminsDialogProps) {
  const [addFormIsCollapsed, setAddFormIsCollapsed] = useState(false);
  const [adminViewerIsCollapsed, setAdminViewerIsCollapsed] = useState(false);
  const { data, isError, error, isFetching } = useFetchCompanyAdmins();

  useEffect(() => {
    if (isError && error && !isFetching) {
      const axiosError = error as AxiosError;
      showErrorToast(
        `${axiosError.response?.data}`,
        axiosError.response?.status
      );
    }
  }, [isError, error, isFetching]);

  if (!info) return null;

  const admins = data?.connectedAdminsByCompany[info.id] || [];

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent
        className="sm:max-w-md md:max-w-xl lg:max-w-4xl xl:max-w-6xl 2xl:max-w-7xl max-h-[80vh] overflow-y-auto"
        onInteractOutside={(event) => event.preventDefault()}
      >
        <DialogHeader>
          <DialogTitle>Manage Admins for {info.name}</DialogTitle>
        </DialogHeader>
        <Collapsible
          open={!addFormIsCollapsed}
          onOpenChange={(open) => setAddFormIsCollapsed(!open)}
        >
          <div className="flex items-center justify-between w-full">
            <h3 className="text-base font-medium">Add new admin</h3>
            <CollapsibleTrigger asChild>
              <Button className="cursor-pointer" variant="ghost" size="icon">
                {addFormIsCollapsed ? <ChevronDown /> : <ChevronUp />}
              </Button>
            </CollapsibleTrigger>
          </div>
          <CollapsibleContent>
            <AddAdminForm companyId={info.id} />
          </CollapsibleContent>
        </Collapsible>
        <FieldSeparator />

        <div>
          {isFetching ? (
            <></>
          ) : (
            <>
              {" "}
              {admins.length > 0 ? (
                <>
                  <Collapsible
                    open={!adminViewerIsCollapsed}
                    onOpenChange={(open) => setAdminViewerIsCollapsed(!open)}
                  >
                    <div className="flex items-center justify-between w-full">
                      <h3 className="text-base font-medium">
                        Connected admins
                      </h3>
                      <CollapsibleTrigger asChild>
                        <Button
                          className="cursor-pointer"
                          variant="ghost"
                          size="icon"
                        >
                          {adminViewerIsCollapsed ? (
                            <ChevronDown />
                          ) : (
                            <ChevronUp />
                          )}
                        </Button>
                      </CollapsibleTrigger>
                    </div>
                    <CollapsibleContent>
                      <ConnectedAdminsViewer
                        admins={admins}
                        companyId={info.id}
                      />
                    </CollapsibleContent>
                  </Collapsible>
                </>
              ) : (
                "No admins found"
              )}{" "}
            </>
          )}
        </div>
      </DialogContent>
    </Dialog>
  );
}
