import { useState } from "react";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
  DialogDescription,
} from "@/components/ui/dialog";
import AddItemButton from "@/components/buttons/AddItemButton";
import AddGameForm from "./AddGameForm";

export default function AddGameButton() {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <Dialog open={isOpen} onOpenChange={setIsOpen}>
      <DialogTrigger asChild>
        <div>
          <AddItemButton text="game" />
        </div>
      </DialogTrigger>
      <DialogContent className="[&>button]:hidden sm:max-w-md md:max-w-xl lg:max-w-4xl xl:max-w-6xl 2xl:max-w-7xl">
        <DialogHeader>
          <DialogTitle>Add game</DialogTitle>
          <DialogDescription className="text-sm">
            Add a new game to the arcade. You can add images once the game has
            been added (through editing the game)
          </DialogDescription>
        </DialogHeader>
        <AddGameForm closeDialog={() => setIsOpen(false)} />
      </DialogContent>
    </Dialog>
  );
}
