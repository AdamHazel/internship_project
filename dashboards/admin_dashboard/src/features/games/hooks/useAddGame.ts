import { useMutation, useQueryClient } from "@tanstack/react-query";
import addGame from "../services/AddGames/addGame";

export default function useAddGame() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: addGame,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["games"] });
    },
  });
}
