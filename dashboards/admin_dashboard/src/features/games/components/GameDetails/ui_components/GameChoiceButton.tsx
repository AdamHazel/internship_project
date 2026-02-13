import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { Pencil } from "lucide-react";
import { CircleX } from "lucide-react";

import { Button } from "@/components/ui/button";
import type { ArcadeGameInformation } from "@/features/games/types";
import { EllipsisVertical } from "lucide-react";

type EllipsisChoiceButtonProps = {
  game: ArcadeGameInformation;
  onEdit: (game: ArcadeGameInformation) => void;
  onDelete: (game: ArcadeGameInformation) => void;
};

export default function GameChoiceButton({
  game,
  onEdit,
  onDelete,
}: EllipsisChoiceButtonProps) {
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
            onSelect={() => onEdit(game)}
          >
            <span>
              <Pencil className="mr-2" />
            </span>
            Edit {game.name}
          </DropdownMenuItem>
          <DropdownMenuItem
            className="cursor-pointer"
            onSelect={() => onDelete(game)}
          >
            <span>
              <CircleX className="mr-2" />
            </span>
            Delete {game.name}
          </DropdownMenuItem>
        </DropdownMenuGroup>
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
