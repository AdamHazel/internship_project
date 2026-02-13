import type { ArcadeModes, EditGameFormData } from "../../types";
import { EditGameFormNames } from "../../constants/edit_game_form_names";

function gameUpdateHasHappenedCheck(
  initialGameData: EditGameFormData,
  updatedGameData: EditGameFormData
): boolean {
  if (
    initialGameData[EditGameFormNames.GAME_NAME] !==
    updatedGameData[EditGameFormNames.GAME_NAME]
  ) {
    return true;
  }
  if (
    initialGameData[EditGameFormNames.GAME_VERSION] !==
    updatedGameData[EditGameFormNames.GAME_VERSION]
  ) {
    return true;
  }
  if (
    initialGameData[EditGameFormNames.GAME_TYPE] !==
    updatedGameData[EditGameFormNames.GAME_TYPE]
  ) {
    return true;
  }
  if (
    initialGameData[EditGameFormNames.GAME_DESCRIPTION] !==
    updatedGameData[EditGameFormNames.GAME_DESCRIPTION]
  ) {
    return true;
  }
  if (
    initialGameData[EditGameFormNames.GAME_LOCATION] !==
    updatedGameData[EditGameFormNames.GAME_LOCATION]
  ) {
    return true;
  }
  if (
    initialGameData[EditGameFormNames.GAME_PRICE_PLAN_ID] !==
    updatedGameData[EditGameFormNames.GAME_PRICE_PLAN_ID]
  ) {
    return true;
  }
  const initialGameDataModes = JSON.stringify(
    (
      initialGameData[
        EditGameFormNames.GAME_SUPPORTED_ARCADE_MODES
      ] as ArcadeModes[]
    ).sort()
  );

  const updatedGameDataModes = JSON.stringify(
    (
      updatedGameData[
        EditGameFormNames.GAME_SUPPORTED_ARCADE_MODES
      ] as ArcadeModes[]
    ).sort()
  );
  if (initialGameDataModes !== updatedGameDataModes) {
    return true;
  }
  return false;
}

export default gameUpdateHasHappenedCheck;
