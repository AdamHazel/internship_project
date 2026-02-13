import { sidebarData } from "./sidebar-data";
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

export default function NavMain() {
  return (
    <SidebarGroup>
      <SidebarMenu>
        {sidebarData.map((item) => (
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
                  {item.items.map((item) => (
                    <SidebarMenuSubItem key={item.title}>
                      <SidebarMenuSubButton asChild>
                        <NavItem to={item.url}>
                          <span className="text-[#454444] text-sm hover:underline hover:underline-offset-3 group-data-[collapsible=icon]:hidden">
                            {item.title}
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
