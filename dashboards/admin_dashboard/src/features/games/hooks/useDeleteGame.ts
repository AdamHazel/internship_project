import { useMutation, useQueryClient } from "@tanstack/react-query";
import deleteGame from "../services/DeleteGames/deleteGame";

export default function useDeleteGame() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: deleteGame,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["games"] });
    },
  });
}
