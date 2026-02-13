import {
  SidebarGroup,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  SidebarMenuSub,
  SidebarMenuSubButton,
  SidebarMenuSubItem,
} from "@/components/ui/sidebar";
import NavItem from "./nav-item";
import type { SidebarItem } from "@/config/sidebar-config";

interface NavMainProps {
  items: SidebarItem[];
}

export default function NavMain({ items }: NavMainProps) {
  return (
    <SidebarGroup>
      <SidebarMenu>
        {items.map((item) => (
          <SidebarMenuItem key={item.title}>
            <SidebarMenuButton size="lg" asChild>
              <div>
                <NavItem to={item.url}>
                  <div className="flex items-center text-[#454444]">
                    {item.icon && (
                      <item.icon className="mr-2 h-4 w-4 group-data-[collapsible=icon]:ml-2" />
                    )}
                    <span className="font-medium group-data-[collapsible=icon]:hidden">
                      {item.title}
                    </span>
                  </div>
                </NavItem>
              </div>
            </SidebarMenuButton>
            {item.items?.length ? (
              <div>
                <SidebarMenuSub>
                  {item.items.map((subItem) => (
                    <SidebarMenuSubItem key={subItem.title}>
                      <SidebarMenuSubButton asChild>
                        <NavItem to={subItem.url}>
                          <span className="text-[#454444] text-sm hover:underline hover:underline-offset-3 group-data-[collapsible=icon]:hidden">
                            {subItem.title}
                          </span>
                        </NavItem>
                      </SidebarMenuSubButton>
                    </SidebarMenuSubItem>
                  ))}
                </SidebarMenuSub>
              </div>
            ) : null}
          </SidebarMenuItem>
        ))}
      </SidebarMenu>
    </SidebarGroup>
  );
}
