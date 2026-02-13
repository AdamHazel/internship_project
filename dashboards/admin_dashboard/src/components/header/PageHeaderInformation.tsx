type PageHeaderInformationProps = {
  title: string;
  subtitle?: string;
  headerStyle?: string;
};

export function PageHeaderInformation({
  title,
  subtitle,
  headerStyle,
}: PageHeaderInformationProps) {
  return (
    <>
      <div>
        <h1 className={headerStyle}>{title}</h1>
        {subtitle && <p className="text-muted-foreground">{subtitle}</p>}
      </div>
    </>
  );
}
