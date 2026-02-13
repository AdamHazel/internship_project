import { useMutation, useQueryClient } from "@tanstack/react-query";
import deleteGameImage from "../services/DeleteGames/deleteGameImage";

export default function useDeleteGameImage() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ gameId, imageUrl }: { gameId: string; imageUrl: string }) =>
      deleteGameImage(gameId, imageUrl),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["games"] });
    },
  });
}
