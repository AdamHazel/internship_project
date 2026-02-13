import { Button } from "@/components/ui/button";
import { CirclePlus } from "lucide-react";

type AddItemButtonProps = {
  text: string;
};
export default function AddItemButton({ text }: AddItemButtonProps) {
  return (
    <Button className="cursor-pointer">
      <span className="hidden md:inline">Add new {text}</span>
      <CirclePlus className="inline md:hidden" />
    </Button>
  );
}
