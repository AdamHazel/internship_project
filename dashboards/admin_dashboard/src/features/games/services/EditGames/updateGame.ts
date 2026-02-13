import { apiPost } from "@/services/api/api_functions";
import type { EditGameFormData } from "@/features/games/types";

export default function updateGame(
  updatedGameData: EditGameFormData
): Promise<void> {
  return apiPost<void>("/Games/update-game", updatedGameData);
}
