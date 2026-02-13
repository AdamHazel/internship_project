import type { ArcadeModes, EditGameFormData } from "../../types";
import { EditGameFormNames } from "../../constants/edit_game_form_names";

function getEditGameFormData(
  form: React.FormEvent<HTMLFormElement>
): EditGameFormData {
  const formData = new FormData(form.currentTarget);
  return {
    [EditGameFormNames.GAME_ID]: formData.get(
      EditGameFormNames.GAME_ID
    ) as string,
    [EditGameFormNames.GAME_NAME]: formData.get(
      EditGameFormNames.GAME_NAME
    ) as string,
    [EditGameFormNames.GAME_VERSION]: Number(
      formData.get(EditGameFormNames.GAME_VERSION)
    ),
    [EditGameFormNames.GAME_TYPE]: formData.get(EditGameFormNames.GAME_TYPE) as
      | "local"
      | "web",
    [EditGameFormNames.GAME_DESCRIPTION]: formData.get(
      EditGameFormNames.GAME_DESCRIPTION
    ) as string,
    [EditGameFormNames.GAME_LOCATION]: formData.get(
      EditGameFormNames.GAME_LOCATION
    ) as string,
    [EditGameFormNames.GAME_PRICE_PLAN_ID]: formData.get(
      EditGameFormNames.GAME_PRICE_PLAN_ID
    ) as string,
    [EditGameFormNames.GAME_SUPPORTED_ARCADE_MODES]: formData
      .getAll(EditGameFormNames.GAME_SUPPORTED_ARCADE_MODES)
      .map(String) as ArcadeModes[],
  };
}

export default getEditGameFormData;
