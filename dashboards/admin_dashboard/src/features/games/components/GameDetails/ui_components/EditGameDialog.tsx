import { useState } from "react";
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
import { ChevronDown, ChevronUp } from "lucide-react";
import { Button } from "@/components/ui/button";
import { FieldSeparator } from "@/components/ui/field";

import GameDetailsForm from "../Form_components/EditGame/GameDetailsForm";
import ImageOverview from "../Image_components/ImageOverview";

import type { ArcadeGameInformation } from "../../../types";

type EditGameDialogProps = {
  open: boolean;
  info: ArcadeGameInformation | null;
  onOpenChange: (open: boolean) => void;
};

export default function EditGameDialog({
  open,
  onOpenChange,
  info,
}: EditGameDialogProps) {
  const [isCollapsed, setIsCollapsed] = useState(false);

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

        <GameDetailsForm gameInfo={info} />

        <FieldSeparator />

        <Collapsible
          open={!isCollapsed}
          onOpenChange={(open) => setIsCollapsed(!open)}
        >
          <div className="flex items-center justify-between w-full">
            <h3 className="text-lg font-semibold">Images</h3>
            <CollapsibleTrigger asChild>
              <Button className="cursor-pointer" variant="ghost" size="icon">
                {isCollapsed ? <ChevronDown /> : <ChevronUp />}
              </Button>
            </CollapsibleTrigger>
          </div>
          <CollapsibleContent>
            <ImageOverview images={info.images} game={info} />
          </CollapsibleContent>
        </Collapsible>
      </DialogContent>
    </Dialog>
  );
}
