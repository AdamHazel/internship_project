import type { NavigationMenuItem } from "./types";
import paths from "@/constants/route_paths";
import { Gamepad2, Building2, Coins } from "lucide-react";

export const sidebarData: NavigationMenuItem[] = [
  {
    title: "Games",
    url: paths.games,
    icon: Gamepad2,
  },
  {
    title: "Price plans",
    url: paths.pricePlans,
    icon: Coins,
  },
  {
    title: "Companies",
    url: paths.companies,
    icon: Building2,
  },
];
