import { useMutation, useQueryClient } from "@tanstack/react-query";
import addPricePlan from "../services/AddPricePlans/addPricePlan";

export default function useAddPricePlan() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: addPricePlan,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["pricePlans"] });
    },
  });
}
