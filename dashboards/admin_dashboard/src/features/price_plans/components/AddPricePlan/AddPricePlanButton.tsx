import { useState } from "react";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "@/components/ui/dialog";
import AddItemButton from "@/components/buttons/AddItemButton";
import AddPricePlanForm from "./AddPricePlanForm";

export default function AddPricePlanButton() {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <Dialog open={isOpen} onOpenChange={setIsOpen}>
      <DialogTrigger asChild>
        <div>
          <AddItemButton text="price plan" />
        </div>
      </DialogTrigger>
      <DialogContent className="[&>button]:hidden sm:max-w-md md:max-w-xl lg:max-w-4xl xl:max-w-6xl 2xl:max-w-7xl">
        <DialogHeader>
          <DialogTitle>Add price plan</DialogTitle>
        </DialogHeader>
        <AddPricePlanForm closeDialog={() => setIsOpen(false)} />
      </DialogContent>
    </Dialog>
  );
}
