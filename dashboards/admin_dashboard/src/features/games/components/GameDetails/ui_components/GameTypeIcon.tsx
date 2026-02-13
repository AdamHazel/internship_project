type GameTypeIconProps = {
  gameType: "web" | "local";
};

export default function GameTypeIcon({ gameType }: GameTypeIconProps) {
  return (
    <div
      className={`
        rounded-sm px-3 py-1 text-sm font-semibold text-white whitespace-nowrap self-start
        ${
          gameType === "web"
            ? "bg-[#454B66]"
            : gameType === "local"
            ? "bg-[#677DB7]"
            : "bg-stone-400"
        }
      `}
    >
      {gameType.toUpperCase()}
    </div>
  );
}
