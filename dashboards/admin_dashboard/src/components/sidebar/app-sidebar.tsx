"use client";

import * as React from "react";

import { NavMain, NavUser, NavItem } from "@/components/navigation";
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
import cy_logo from "/icons/cy_logo.svg";

export function AppSidebar({ ...props }: React.ComponentProps<typeof Sidebar>) {
  return (
    <Sidebar collapsible="icon" {...props}>
      <SidebarHeader>
        <SidebarMenu>
          <SidebarMenuItem>
            <SidebarMenuButton>
              <div className="w-full">
                <NavItem to="/">
                  <div className="flex justify-between items-center ">
                    <img src={cy_logo} alt="Cy Logo" className="h-5 w-5" />
                    <span className="font-light text-lg group-data-[collapsible=icon]:hidden">
                      // Admin Dashboard
                    </span>
                  </div>
                </NavItem>
              </div>
            </SidebarMenuButton>
          </SidebarMenuItem>
        </SidebarMenu>
      </SidebarHeader>
      <SidebarContent>
        <NavMain />
      </SidebarContent>
      <SidebarFooter>
        <NavUser />
      </SidebarFooter>
      <SidebarRail />
    </Sidebar>
  );
}
