import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { Pencil, CircleX, Users } from "lucide-react";

import { Button } from "@/components/ui/button";
import type { CompanyInformationWithLocations } from "../../types";
import { EllipsisVertical } from "lucide-react";

type CompanyChoiceButtonProps = {
  company: CompanyInformationWithLocations;
  onEdit: (company: CompanyInformationWithLocations) => void;
  onDelete: (company: CompanyInformationWithLocations) => void;
  onManage: (company: CompanyInformationWithLocations) => void;
};

export default function CompanyChoiceButton({
  company,
  onEdit,
  onDelete,
  onManage,
}: CompanyChoiceButtonProps) {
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
            onSelect={() => onEdit(company)}
          >
            <span>
              <Pencil className="mr-2" />
            </span>
            Edit details
          </DropdownMenuItem>
          <DropdownMenuItem
            className="cursor-pointer"
            onSelect={() => onManage(company)}
          >
            <span>
              <Users className="mr-2" />
            </span>
            Manage admins
          </DropdownMenuItem>
          <DropdownMenuItem
            className="cursor-pointer"
            onSelect={() => onDelete(company)}
          >
            <span>
              <CircleX className="mr-2" />
            </span>
            Delete {company.name}
          </DropdownMenuItem>
        </DropdownMenuGroup>
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
