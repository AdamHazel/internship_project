import type { AddGameFormData, ArcadeModes } from "../../types";
import { AddGameFormNames } from "../../constants/add_game_form_names";

function getAddGameFormData(
  form: React.FormEvent<HTMLFormElement>,
  arcadeModes: ArcadeModes[]
): AddGameFormData {
  const formData = new FormData(form.currentTarget);

  return {
    [AddGameFormNames.GAME_NAME]: formData.get(
      AddGameFormNames.GAME_NAME
    ) as string,
    [AddGameFormNames.GAME_VERSION]: Number(
      formData.get(AddGameFormNames.GAME_VERSION)
    ),
    [AddGameFormNames.GAME_TYPE]: formData.get(AddGameFormNames.GAME_TYPE) as
      | "local"
      | "web",
    [AddGameFormNames.GAME_DESCRIPTION]: formData.get(
      AddGameFormNames.GAME_DESCRIPTION
    ) as string,
    [AddGameFormNames.GAME_LOCATION]: formData.get(
      AddGameFormNames.GAME_LOCATION
    ) as string,
    [AddGameFormNames.GAME_PRICE_PLAN_ID]: formData.get(
      AddGameFormNames.GAME_PRICE_PLAN_ID
    ) as string,
    [AddGameFormNames.GAME_SUPPORTED_ARCADE_MODES]: arcadeModes,
  };
}

export default getAddGameFormData;
