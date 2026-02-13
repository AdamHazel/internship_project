"use client";

import * as React from "react";

import NavMain from "@/components/navigation/nav-main";
import NavUser from "@/components/navigation/nav-user";
import NavItem from "@/components/navigation/nav-item";
import {
  Sidebar,
  SidebarContent,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  SidebarFooter,
  SidebarHeader,
  SidebarRail,
} from "@/components/ui/sidebar";
import { Building2 } from "lucide-react";
import { useAuth } from "@/context/AuthContext";
import { getFilteredSidebar } from "@/config/sidebar-config";
import { ModeToggle } from "@/components/mode-toggle";

export function AppSidebar({ ...props }: React.ComponentProps<typeof Sidebar>) {
  const { user } = useAuth();

  const sidebarItems = user ? getFilteredSidebar(user.role) : [];

  return (
    <Sidebar collapsible="icon" {...props}>
      <SidebarHeader>
        <SidebarMenu>
          <SidebarMenuItem>
            <SidebarMenuButton>
              <div className="w-full">
                <NavItem to="/">
                  <div className="flex justify-between items-center ">
                    <Building2 className="h-5 w-5" />
                    <span className="font-light text-lg group-data-[collapsible=icon]:hidden">
                      / Portal
                    </span>
                  </div>
                </NavItem>
              </div>
            </SidebarMenuButton>
          </SidebarMenuItem>
        </SidebarMenu>
        <div className="px-3 py-2 group-data-[collapsible=icon]:px-2">
          <ModeToggle />
        </div>
      </SidebarHeader>
      <SidebarContent>
        <NavMain items={sidebarItems} />
      </SidebarContent>
      <SidebarFooter>
        <NavUser />
      </SidebarFooter>
      <SidebarRail />
    </Sidebar>
  );
}
