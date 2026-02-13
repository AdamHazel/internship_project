import { useMutation, useQueryClient } from "@tanstack/react-query";
import deletePricePlan from "../services/DeletePricePlans/deletePricePlan";

export default function useDeletePricePlan() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: deletePricePlan,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["pricePlans"] });
      queryClient.invalidateQueries({ queryKey: ["games"] });
    },
  });
}
