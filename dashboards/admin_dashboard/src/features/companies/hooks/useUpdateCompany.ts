import { useMutation, useQueryClient } from "@tanstack/react-query";
import updateCompany from "../services/EditCompany/updateCompany";

export default function useUpdateCompany() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: updateCompany,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["companies"] });
    },
  });
}
