import { useMutation, useQueryClient } from "@tanstack/react-query";
import updatePricePlan from "../services/EditPricePlans/updatePricePlan";

export default function useUpdatePricePlan() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: updatePricePlan,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["pricePlans"] });
      queryClient.invalidateQueries({ queryKey: ["games"] });
    },
  });
}
