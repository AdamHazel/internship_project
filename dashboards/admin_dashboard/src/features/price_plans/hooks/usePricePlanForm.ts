import { usePricePlanFormStore } from "../stores/useAddPricePlanStore";

export default function usePricePlanForm() {
  const formData = usePricePlanFormStore((state) => state.formData);
  const updateField = usePricePlanFormStore((state) => state.updateField);
  const resetForm = usePricePlanFormStore((state) => state.resetForm);
  return { formData, updateField, resetForm };
}
