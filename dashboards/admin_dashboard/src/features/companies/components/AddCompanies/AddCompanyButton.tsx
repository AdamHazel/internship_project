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
import AddCompanyForm from "./AddCompanyForm";

export default function AddCompanyButton() {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <Dialog open={isOpen} onOpenChange={setIsOpen}>
      <DialogTrigger asChild>
        <div>
          <AddItemButton text="company" />
        </div>
      </DialogTrigger>
      <DialogContent className="[&>button]:hidden sm:max-w-md md:max-w-xl lg:max-w-4xl xl:max-w-6xl 2xl:max-w-7xl">
        <DialogHeader>
          <DialogTitle>Add company</DialogTitle>
          <DialogDescription className="text-sm">
            Add a new company to the system.
          </DialogDescription>
        </DialogHeader>
        <AddCompanyForm closeDialog={() => setIsOpen(false)} />
      </DialogContent>
    </Dialog>
  );
}
