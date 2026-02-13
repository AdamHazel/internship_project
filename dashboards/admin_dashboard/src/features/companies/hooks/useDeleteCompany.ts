import { useMutation, useQueryClient } from "@tanstack/react-query";
import deleteCompany from "../services/DeleteCompany/deleteCompany";

export default function useDeleteCompany() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: deleteCompany,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["companies"] });
    },
  });
}
