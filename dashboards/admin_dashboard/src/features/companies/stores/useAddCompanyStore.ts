import { create } from "zustand";
import { AddCompanyFormNames } from "../constants/add_company_form_names";
import type { AddCompanyFormData } from "../types";

type AddCompanyFormStore = {
  formData: AddCompanyFormData;
  updateField: <K extends keyof AddCompanyFormData>(
    field: K,
    value: AddCompanyFormData[K]
  ) => void;
  resetForm: () => void;
};

const defaultFormData: AddCompanyFormData = {
  [AddCompanyFormNames.COMPANY_NAME]: "",
  [AddCompanyFormNames.COMPANY_CONTACT_EMAIL]: "",
};

export const useAddCompanyFormStore = create<AddCompanyFormStore>((set) => ({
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
