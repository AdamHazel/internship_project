import { useAddGameFormStore } from "../stores/useAddGameStore";

export default function useAddGameForm() {
  const formData = useAddGameFormStore((state) => state.formData);
  const updateField = useAddGameFormStore((state) => state.updateField);
  const resetForm = useAddGameFormStore((state) => state.resetForm);
  return { formData, updateField, resetForm };
}
