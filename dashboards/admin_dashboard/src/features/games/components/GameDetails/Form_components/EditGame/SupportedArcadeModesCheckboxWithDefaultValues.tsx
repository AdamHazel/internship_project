import { useState } from "react";
import { Checkbox } from "@/components/ui/checkbox";
import { Label } from "@/components/ui/label";

import type { ArcadeModes } from "@/features/games/types";

type SupportedArcadeModesCheckboxProps = {
  name: string;
  defaultValue: ArcadeModes[];
};

export default function SupportedArcadeModesCheckboxWithDefaultValues({
  name,
  defaultValue,
}: SupportedArcadeModesCheckboxProps) {
  const [value, setValue] = useState<ArcadeModes[]>(defaultValue);

  const modes: ArcadeModes[] = ["1-player", "2-player", "LAN"];

  const toggle = (mode: ArcadeModes, checked: boolean) => {
    setValue((prev) =>
      checked ? [...prev, mode] : prev.filter((m) => m !== mode)
    );
  };

  return (
    <div className="flex flex-col gap-5 lg:flex-row lg:gap-10">
      {modes.map((mode) => {
        const id = `${name}-${mode}`;
        const isChecked = value.includes(mode);

        return (
          <div key={mode} className="flex items-center gap-2">
            {isChecked && <input type="hidden" name={name} value={mode} />}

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
