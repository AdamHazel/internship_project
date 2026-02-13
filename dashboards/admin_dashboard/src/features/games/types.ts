import type { SimplePricePlanInformation } from "../price_plans/types";
import { EditGameFormNames } from "./constants/edit_game_form_names";
import { AddGameFormNames } from "./constants/add_game_form_names";

export type ImageCategory = "Main" | "Other";
export type GameType = "local" | "web";
export type ArcadeModes = "1-player" | "2-player" | "LAN";

export type ArcadeGameInformation = {
  id: string;
  name: string;
  version: number;
  game_type: "local" | "web";
  description: string;
  location: string;

  images: {
    main: string | null;
    other: string[] | null;
  };

  videos: string[];

  supported_arcade_modes: ArcadeModes[];

  other_information: Record<string, unknown>;

  basicPricePlanOverview: SimplePricePlanInformation;
};

export type EditGameFormData = {
  [EditGameFormNames.GAME_ID]: string;
  [EditGameFormNames.GAME_NAME]: string;
  [EditGameFormNames.GAME_VERSION]: number;
  [EditGameFormNames.GAME_TYPE]: "local" | "web";
  [EditGameFormNames.GAME_DESCRIPTION]: string;
  [EditGameFormNames.GAME_LOCATION]: string;
  [EditGameFormNames.GAME_PRICE_PLAN_ID]: string;
  [EditGameFormNames.GAME_SUPPORTED_ARCADE_MODES]: ArcadeModes[];
};

export type AddGameFormData = {
  [AddGameFormNames.GAME_NAME]: string;
  [AddGameFormNames.GAME_VERSION]: number;
  [AddGameFormNames.GAME_TYPE]: "local" | "web";
  [AddGameFormNames.GAME_DESCRIPTION]: string;
  [AddGameFormNames.GAME_LOCATION]: string;
  [AddGameFormNames.GAME_PRICE_PLAN_ID]: string;
  [AddGameFormNames.GAME_SUPPORTED_ARCADE_MODES]: ArcadeModes[];
};
