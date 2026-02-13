import type { LucideIcon } from "lucide-react";

export type NavigationMenuItem = {
  title: string;
  url: string;
  icon?: LucideIcon;
  items?: {
    title: string;
    url: string;
  }[];
};
