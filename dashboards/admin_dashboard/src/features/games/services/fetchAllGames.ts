import type { ArcadeGameInformation } from "../types";
import { apiGet } from "@/services/api/api_functions";

export default function fetchAllGames(): Promise<ArcadeGameInformation[]> {
  return apiGet<ArcadeGameInformation[]>("/Games/fetch-all-games");
}
