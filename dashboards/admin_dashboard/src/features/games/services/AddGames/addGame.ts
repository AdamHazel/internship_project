import { apiPost } from "@/services/api/api_functions";
import type { AddGameFormData } from "../../types";

export default function addGame(newGameData: AddGameFormData): Promise<void> {
  return apiPost<void>("/Games/add-game", newGameData);
}
