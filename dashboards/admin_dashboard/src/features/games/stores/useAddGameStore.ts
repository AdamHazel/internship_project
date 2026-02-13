import { create } from "zustand";
import { AddGameFormNames } from "../constants/add_game_form_names";
import type { AddGameFormData } from "../types";

type AddGameFormStore = {
  formData: AddGameFormData;
  updateField: <K extends keyof AddGameFormData>(
    field: K,
    value: AddGameFormData[K]
  ) => void;
  resetForm: () => void;
};

const defaultFormData: AddGameFormData = {
  [AddGameFormNames.GAME_NAME]: "",
  [AddGameFormNames.GAME_VERSION]: 0,
  [AddGameFormNames.GAME_TYPE]: "web",
  [AddGameFormNames.GAME_DESCRIPTION]: "",
  [AddGameFormNames.GAME_LOCATION]: "",
  [AddGameFormNames.GAME_PRICE_PLAN_ID]: "",
  [AddGameFormNames.GAME_SUPPORTED_ARCADE_MODES]: [],
};

export const useAddGameFormStore = create<AddGameFormStore>((set) => ({
  formData: defaultFormData,

  updateField: (field, value) =>
    set((state) => ({
      formData: {
        ...state.formData,
        [field]: value,
      },
    })),

  resetForm: () =>
    set({
      formData: defaultFormData,
    }),
}));
