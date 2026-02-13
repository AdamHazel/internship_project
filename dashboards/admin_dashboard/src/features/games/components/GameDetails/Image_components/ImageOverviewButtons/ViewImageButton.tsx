import { Button } from "@/components/ui/button";

type ViewImageButtonProps = {
  imageUrl: string;
};

export default function ViewImageButton({ imageUrl }: ViewImageButtonProps) {
  const handleViewImage = () => {
    window.open(imageUrl, "_blank");
  };

  return (
    <Button
      className="cursor-pointer bg-[#334E29] hover:bg-[#507046] outline-none"
      onClick={handleViewImage}
    >
      View Image
    </Button>
  );
}
