import { useMutation, useQueryClient } from "@tanstack/react-query";
import addCompany from "../services/AddCompany/addCompany";

export default function useAddCompany() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: addCompany,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["companies"] });
    },
  });
}
