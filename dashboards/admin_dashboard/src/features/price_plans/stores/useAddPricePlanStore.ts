import { create } from "zustand";

type PricePlanFormData = {
  planName: string;
  priceKr: number;
  priceOre: number;
  description: string;
};

type PricePlanFormStore = {
  formData: PricePlanFormData;
  updateField: (field: keyof PricePlanFormData, value: string | number) => void;
  resetForm: () => void;
};

export const usePricePlanFormStore = create<PricePlanFormStore>((set) => ({
  formData: {
    planName: "",
    priceKr: 0,
    priceOre: 0,
    description: "",
  },
  updateField: (field, value) =>
    set((state) => ({
      formData: {
        ...state.formData,
        [field]: value,
      },
    })),
  resetForm: () =>
    set({
      formData: {
        planName: "",
        priceKr: 0,
        priceOre: 0,
        description: "",
      },
    }),
}));
