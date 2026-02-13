import { Checkbox } from "@/components/ui/checkbox";
import { Label } from "@/components/ui/label";

import type { ArcadeModes } from "@/features/games/types";

type SupportedArcadeModesCheckboxProps = {
  name: string;
  value: ArcadeModes[];
  onChange: (newValue: ArcadeModes[]) => void;
};

export default function SupportedArcadeModesCheckbox({
  name,
  value,
  onChange,
}: SupportedArcadeModesCheckboxProps) {
  const modes: ArcadeModes[] = ["1-player", "2-player", "LAN"];

  const toggle = (mode: ArcadeModes, checked: boolean) => {
    if (checked) {
      onChange([...value, mode]);
    } else {
      onChange(value.filter((m) => m !== mode));
    }
  };

  return (
    <div className="flex flex-col gap-5 lg:flex-row lg:gap-10">
      {modes.map((mode) => {
        const id = `${name}-${mode}`;
        const isChecked = value.includes(mode);

        return (
          <div key={mode} className="flex items-center gap-2">
            <Checkbox
              id={id}
              checked={isChecked}
              onCheckedChange={(val) => toggle(mode, Boolean(val))}
            />
            <Label htmlFor={id}>{mode}</Label>
          </div>
        );
      })}
    </div>
  );
}
