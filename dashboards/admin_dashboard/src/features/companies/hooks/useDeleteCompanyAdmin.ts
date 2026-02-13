import { useMutation, useQueryClient } from "@tanstack/react-query";
import deleteCompanyAdmin from "../services/DeleteAdmin/deleteCompanyAdmin";

export default function useDeleteCompanyAdmin() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      companyId,
      userId,
    }: {
      companyId: string;
      userId: string;
    }) => deleteCompanyAdmin(companyId, userId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["companyAdmins"] });
    },
  });
}
