import { SidebarTrigger } from "@/components/ui/sidebar";
import { useIsMobile } from "@/hooks/use-mobile";
import { PageHeaderInformation } from "./PageHeaderInformation";

type PageHeaderProps = {
  title: string;
  subtitle?: string;
};

export default function PageHeader({ title, subtitle }: PageHeaderProps) {
  const isMobile = useIsMobile();
  return (
    <div className="flex">
      {isMobile ? (
        <>
          <SidebarTrigger className="mr-2" />
          <PageHeaderInformation
            title={title}
            subtitle={subtitle}
            headerStyle="text-xl"
          />
        </>
      ) : (
        <>
          <PageHeaderInformation
            title={title}
            subtitle={subtitle}
            headerStyle="text-3xl"
          />
        </>
      )}
    </div>
  );
}
