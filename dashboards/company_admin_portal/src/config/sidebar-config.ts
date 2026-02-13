import { UserRole } from "@/types/auth";
import { Home, Building2, MapPin, UserCog, Users, Gamepad2, type LucideIcon } from "lucide-react";

export interface SidebarItem {
  title: string;
  url: string;
  icon: LucideIcon;
  roles: UserRole[]; // Which roles can see this menu item
  items?: { title: string; url: string; roles?: UserRole[] }[];
}

export const sidebarConfig: SidebarItem[] = [
  {
    title: "Home",
    url: "/",
    icon: Home,
    roles: [UserRole.NewbringerAdmin, UserRole.CompanyAdmin, UserRole.LocationAdmin, UserRole.LocationOperator],
  },
  // NOTE: NewbringerAdmin only sees Home - other admins working on their sections
  {
    title: "Games",
    url: "/games",
    icon: Gamepad2,
    roles: [], // Disabled for now - other team working on this
    items: [
      { title: "Price Plans", url: "/games/price-plans" },
    ],
  },
  {
    title: "Companies",
    url: "/companies",
    icon: Building2,
    roles: [], // Disabled for now - other team working on this
  },
  {
    title: "Company Admins",
    url: "/company-admins",
    icon: UserCog,
    roles: [UserRole.CompanyAdmin],
  },
  {
    title: "Locations",
    url: "/locations",
    icon: MapPin,
    roles: [UserRole.CompanyAdmin, UserRole.LocationAdmin],
  },
  {
    title: "Location Admins",
    url: "/location-admins",
    icon: UserCog,
    roles: [UserRole.CompanyAdmin, UserRole.LocationAdmin],
  },
  {
    title: "Location Operators",
    url: "/location-operators",
    icon: Users,
    roles: [UserRole.LocationAdmin],
  },
];

// Filter sidebar items based on user role
export function getFilteredSidebar(userRole: UserRole): SidebarItem[] {
  return sidebarConfig
    .filter((item) => item.roles.includes(userRole))
    .map((item) => ({
      ...item,
      items: item.items?.filter((subItem) => 
        !subItem.roles || subItem.roles.includes(userRole)
      ),
    }));
}
