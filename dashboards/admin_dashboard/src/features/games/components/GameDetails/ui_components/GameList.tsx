import type { ArcadeGameInformation } from "../../../types";
import { useState } from "react";
import GameTile from "./GameTile";
import EditGameDialog from "./EditGameDialog";
import DeleteGameDialog from "./DeleteGameDialog";

type GameListProps = {
  games: ArcadeGameInformation[];
};

export default function GameList({ games }: GameListProps) {
  const [editingGameId, setEditingGameId] = useState<string | null>(null);
  const [deletingGameId, setDeletingGameId] = useState<string | null>(null);

  const editingGame =
    editingGameId != null
      ? games.find((g) => g.id === editingGameId) ?? null
      : null;

  const deletingGame =
    deletingGameId != null
      ? games.find((g) => g.id === deletingGameId) ?? null
      : null;

  return (
    <>
      <div className="grid gap-6 sm:grid-cols-1 md:grid-cols-2 lg:grid-cols-2 xl:grid-cols-4 2xl:grid-cols-5">
        {games.map((game) => (
          <GameTile
            key={game.id}
            info={game}
            onEdit={(g) => setEditingGameId(g.id)}
            onDelete={(g) => setDeletingGameId(g.id)}
          />
        ))}
      </div>

      <EditGameDialog
        open={!!editingGame}
        info={editingGame}
        onOpenChange={(open) => {
          if (!open) setEditingGameId(null);
        }}
      />

      <DeleteGameDialog
        open={!!deletingGame}
        game={deletingGame}
        onOpenChange={(open) => {
          if (!open) setDeletingGameId(null);
        }}
      />
    </>
  );
}
