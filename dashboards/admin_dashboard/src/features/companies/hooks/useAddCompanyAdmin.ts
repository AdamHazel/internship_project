import { useMutation, useQueryClient } from "@tanstack/react-query";
import addCompanyAdmin from "../services/AddAdmin/addCompanyAdmin";

export default function useAddCompanyAdmin() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: addCompanyAdmin,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["companyAdmins"] });
    },
  });
}
