import { useMutation, useQueryClient } from "@tanstack/react-query";
import updateGame from "../services/EditGames/updateGame";

export default function useUpdateGame() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: updateGame,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["games"] });
    },
  });
}
