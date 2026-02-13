import { Input } from "@/components/ui/input";

type SearchBarProps = {
  query: string;
  setSearchQuery: (search: string) => void;
  placeholder?: string;
};

export default function GeneralSearchbar({
  query,
  setSearchQuery,
  placeholder = "Search...",
}: SearchBarProps) {
  return (
    <div className="flex">
      <Input
        type="text"
        placeholder={placeholder}
        value={query}
        onChange={(e) => setSearchQuery(e.target.value)}
      ></Input>
    </div>
  );
}
