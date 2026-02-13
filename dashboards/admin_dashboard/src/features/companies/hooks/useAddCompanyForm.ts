import { useAddCompanyFormStore } from "../stores/useAddCompanyStore";

export default function useAddCompanyForm() {
  const formData = useAddCompanyFormStore((state) => state.formData);
  const updateField = useAddCompanyFormStore((state) => state.updateField);
  const resetForm = useAddCompanyFormStore((state) => state.resetForm);
  return { formData, updateField, resetForm };
}
