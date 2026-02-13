import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

import type { GameType } from "@/features/games/types";

type GameTypeSelectorProps = {
  id: string;
  name: string;
  value: GameType;
  onChange: (value: GameType) => void;
};

export default function GameTypeSelector({
  id,
  name,
  value,
  onChange,
}: GameTypeSelectorProps) {
  return (
    <>
      <input type="hidden" name={name} value={value} />
      <Select value={value} onValueChange={(val) => onChange(val as GameType)}>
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
