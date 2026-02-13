import type { ReactNode } from "react";
import { NavLink } from "react-router-dom";

type NavItemProps = {
  to: string;
  children: ReactNode;
};

export default function NavItem({ to, children }: NavItemProps) {
  return <NavLink to={to}>{children}</NavLink>;
}
