import { apiDelete } from "@/services/api/api_functions";

export default function deleteGame(gameId: string): Promise<void> {
  return apiDelete<void>(`/Games/delete-game/${gameId}`);
}
