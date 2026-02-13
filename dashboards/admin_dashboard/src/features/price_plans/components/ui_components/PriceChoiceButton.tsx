import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";

import { Button } from "@/components/ui/button";
import { EllipsisVertical } from "lucide-react";

import { Pencil } from "lucide-react";
import { CircleX } from "lucide-react";

import type { SimplePricePlanInformation } from "../../types";

type PriceChoiceButtonProps = {
  plan: SimplePricePlanInformation;
  onEdit: (plan: SimplePricePlanInformation) => void;
  onDelete: (plan: SimplePricePlanInformation) => void;
};

export default function PriceChoiceButton({
  plan,
  onEdit,
  onDelete,
}: PriceChoiceButtonProps) {
  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button
          variant="ghost"
          className="p-0 h-full hover:bg-transparent focus:ring-2 cursor-pointer"
        >
          <EllipsisVertical />
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="start">
        <DropdownMenuGroup>
          <DropdownMenuItem
            className="cursor-pointer"
            onSelect={() => onEdit(plan)}
          >
            <span>
              <Pencil className="mr-2" />
            </span>
            Edit {plan.pricePlanName}
          </DropdownMenuItem>
          <DropdownMenuItem
            className="cursor-pointer"
            onSelect={() => onDelete(plan)}
          >
            <span>
              <CircleX className="mr-2" />
            </span>
            Delete {plan.pricePlanName}
          </DropdownMenuItem>
        </DropdownMenuGroup>
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
