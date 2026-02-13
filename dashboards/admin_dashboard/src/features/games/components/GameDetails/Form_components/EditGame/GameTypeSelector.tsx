import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { useState } from "react";

type GameTypeSelectorProps = {
  id: string;
  name: string;
  defaultValue: string;
};

export default function GameTypeSelector({
  id,
  name,
  defaultValue,
}: GameTypeSelectorProps) {
  const [value, setValue] = useState<string>(defaultValue);
  return (
    <>
      <input type="hidden" name={name} value={value} />
      <Select value={value} onValueChange={setValue}>
        <SelectTrigger id={id} className="w-full">
          <SelectValue placeholder="Select Game Type" />
        </SelectTrigger>
        <SelectContent>
          <SelectItem value="web">Web</SelectItem>
          <SelectItem value="local">Local</SelectItem>
        </SelectContent>
      </Select>
    </>
  );
}
